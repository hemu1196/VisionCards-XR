"""
VisionCards XR — Context-Aware Educational Knowledge Retriever
Reads MacBook's AIKnowledgeBase directly (61 docs + 75 FAQs across 5 modules)
without duplicating content or requiring external vector database packages.
"""

from __future__ import annotations

import json
import math
import os
import re
from pathlib import Path
from typing import Any, Dict, List, Optional, Tuple

ALLOWED_ACTIONS = {
    "HighlightStructure",
    "IsolateStructure",
    "HideStructure",
    "RestoreModel",
    "SetLabelsVisible",
    "SetVisualizationMode",
    "SetCrossSection",
    "StartGuidedLesson",
}

STOPWORDS = {
    "the", "a", "an", "is", "are", "was", "were", "in", "on", "of", "to", "for", "and",
    "or", "it", "this", "that", "what", "how", "why", "who", "where", "when", "does",
    "do", "can", "you", "me", "my", "please", "tell", "about", "explain", "show", "give",
}


def tokenize(text: str) -> List[str]:
    if not text:
        return []
    # Retain English words + Telugu Unicode blocks (U+0C00-U+0C7F)
    tokens = re.findall(r"[a-zA-Z0-9\u0C00-\u0C7F]{2,}", text.lower())
    return [t for t in tokens if t not in STOPWORDS]


def normalize_module_id(raw: Optional[str]) -> Optional[str]:
    if not raw:
        return None
    val = raw.strip().lower()
    aliases = {
        "human_skull": "skull",
        "human_heart": "heart",
        "human_brain": "brain",
        "solar_system": "solar-system",
        "solarsystem": "solar-system",
    }
    return aliases.get(val, val)


class KnowledgeRetriever:
    def __init__(self, kb_root: Optional[Path] = None):
        if kb_root is None:
            kb_root = Path(__file__).resolve().parent.parent / "AIKnowledgeBase"
        self.kb_root = Path(kb_root)
        self.entries: List[Dict[str, Any]] = []
        self.component_lookup: Dict[str, List[Dict[str, str]]] = {}
        self.idf: Dict[str, float] = {}
        self._load()

    def _load(self) -> None:
        index_path = self.kb_root / "index.json"
        if not index_path.exists():
            raise FileNotFoundError(f"AIKnowledgeBase index missing at {index_path}")
        index = json.loads(index_path.read_text(encoding="utf-8"))

        for mod in index.get("modules", []):
            mod_id = mod["module_id"]
            k_path = self.kb_root / mod_id / "knowledge.json"
            f_path = self.kb_root / mod_id / "faqs.json"

            if k_path.exists():
                k_data = json.loads(k_path.read_text(encoding="utf-8"))
                for doc in k_data.get("documents", []):
                    title_en = doc.get("title", "")
                    title_te = doc.get("title_te", title_en)
                    c_en = doc.get("content_en", "")
                    c_te = doc.get("content_te", c_en)
                    text = f"{title_en} {title_te} {c_en} {c_te} {doc.get('component_id') or ''}"
                    self.entries.append({
                        "doc_id": doc.get("doc_id", ""),
                        "kind": "doc",
                        "module_id": mod_id,
                        "card_id": doc.get("card_id", mod.get("card_id", "")),
                        "component_id": doc.get("component_id"),
                        "title_en": title_en,
                        "title_te": title_te,
                        "content_en": c_en,
                        "content_te": c_te,
                        "source_title": doc.get("source_title", ""),
                        "source_url": doc.get("source_url", ""),
                        "tokens": tokenize(text),
                    })
                    cid = doc.get("component_id")
                    if cid:
                        self.component_lookup.setdefault(mod_id, []).append({
                            "component_id": cid,
                            "name_en": title_en.lower(),
                            "name_te": title_te.lower(),
                        })

            if f_path.exists():
                f_data = json.loads(f_path.read_text(encoding="utf-8"))
                for faq in f_data.get("faqs", []):
                    q_en = faq.get("question_en", "")
                    q_te = faq.get("question_te", q_en)
                    a_en = faq.get("answer_en", "")
                    a_te = faq.get("answer_te", a_en)
                    text = f"{q_en} {q_te} {a_en} {a_te} {faq.get('component_id') or ''}"
                    self.entries.append({
                        "doc_id": faq.get("doc_id", ""),
                        "kind": "faq",
                        "module_id": mod_id,
                        "card_id": faq.get("card_id", mod.get("card_id", "")),
                        "component_id": faq.get("component_id"),
                        "title_en": q_en,
                        "title_te": q_te,
                        "content_en": a_en,
                        "content_te": a_te,
                        "source_title": faq.get("source_title", ""),
                        "source_url": faq.get("source_url", ""),
                        "tokens": tokenize(text),
                    })

        # Compute IDF weights
        n_docs = max(1, len(self.entries))
        df: Dict[str, int] = {}
        for e in self.entries:
            for t in set(e["tokens"]):
                df[t] = df.get(t, 0) + 1
        self.idf = {t: math.log((n_docs + 1.0) / (cnt + 1.0)) + 1.0 for t, cnt in df.items()}

    def search(
        self,
        question: str,
        active_module_id: Optional[str] = None,
        selected_component_id: Optional[str] = None,
        top_k: int = 3,
    ) -> List[Tuple[float, Dict[str, Any]]]:
        q_tokens = tokenize(question)
        ql = (question or "").lower()
        mod_norm = normalize_module_id(active_module_id)
        scored: List[Tuple[float, Dict[str, Any]]] = []

        for e in self.entries:
            e_tok_set = set(e["tokens"])
            title_tok_set = set(tokenize(f"{e['title_en']} {e['title_te']}"))
            score = 0.0
            for qt in q_tokens:
                if qt in e_tok_set:
                    score += self.idf.get(qt, 1.0)
                if qt in title_tok_set:
                    score += self.idf.get(qt, 1.0) * 1.4
            if ql and ql in e["title_en"].lower():
                score += 6.0
            # Context boosts (keeps explanations anchored to the currently viewed card & part)
            if mod_norm and e["module_id"] == mod_norm:
                score += 2.2
            if selected_component_id and e["component_id"] == selected_component_id:
                score += 3.5
            # Slight boost for concise FAQs when question phrased directly
            if e["kind"] == "faq" and score > 0:
                score *= 1.08
            if score > 0:
                scored.append((score, e))

        scored.sort(key=lambda x: x[0], reverse=True)
        return scored[:top_k]

    def infer_safe_command(
        self,
        question: str,
        active_module_id: Optional[str],
        top_hit: Optional[Dict[str, Any]],
    ) -> Optional[Dict[str, Any]]:
        """Derives ONLY allowlisted structured UI commands from clear intent phrases."""
        ql = (question or "").strip().lower()
        mod_norm = normalize_module_id(active_module_id)

        if any(p in ql for p in ("restore", "reset model", "show all")):
            return {"action": "RestoreModel"}
        if any(p in ql for p in ("hide labels", "turn off labels")):
            return {"action": "SetLabelsVisible", "boolValue": False}
        if any(p in ql for p in ("show labels", "enable labels", "label")):
            return {"action": "SetLabelsVisible", "boolValue": True}
        if "color code" in ql or "color-code" in ql or "colour" in ql:
            return {"action": "SetVisualizationMode", "visualizationMode": "ColorCoded"}
        if "natural view" in ql or "natural color" in ql:
            return {"action": "SetVisualizationMode", "visualizationMode": "Natural"}
        if "cross section" in ql or "cross-section" in ql or "slice" in ql:
            axis = "Vertical" if "vertical" in ql else "Horizontal"
            return {"action": "SetCrossSection", "crossSectionAxis": axis, "normalizedPosition": 0.5}
        if "lesson" in ql or "guided" in ql:
            lesson_map = {
                "earth": "earth_layers",
                "skull": "skull_intro",
                "solar-system": "solar_overview",
                "heart": "heart_chambers",
                "volcano": "volcano_structure",
            }
            if mod_norm in lesson_map:
                return {"action": "StartGuidedLesson", "lessonId": lesson_map[mod_norm]}

        # Check explicit highlight/isolate requests matching a known component
        if any(p in ql for p in ("show me", "highlight", "where is", "focus on", "select", "isolate")):
            target_cid = None
            target_mods = [mod_norm] if mod_norm else list(self.component_lookup.keys())
            for m in target_mods:
                for comp in self.component_lookup.get(m, []):
                    if comp["name_en"] and comp["name_en"] in ql:
                        target_cid = comp["component_id"]
                        break
                if target_cid:
                    break
            if not target_cid and top_hit and top_hit.get("component_id"):
                target_cid = top_hit["component_id"]
            if target_cid:
                act = "IsolateStructure" if "isolate" in ql else "HighlightStructure"
                return {"action": act, "structureId": target_cid}

        return None

    def answer(self, payload: Dict[str, Any]) -> Dict[str, Any]:
        question = str(payload.get("studentQuestion") or payload.get("question") or "").strip()
        active_model = payload.get("activeModelId") or payload.get("moduleId") or ""
        selected_comp = payload.get("selectedStructureId") or payload.get("componentId") or ""
        lang = str(payload.get("preferredLanguage") or payload.get("language") or "en").lower()
        if lang not in ("en", "te"):
            lang = "en"

        if not question:
            return {
                "answer": "Please enter a science question." if lang == "en" else "దయచేసి ఒక సైన్స్ ప్రశ్నను అడగండి.",
                "language": lang,
                "source_mode": "local_retrieval",
                "citations": [],
                "command": None,
                "model_context": active_model,
                "component_context": selected_comp,
            }

        hits = self.search(question, active_module_id=active_model, selected_component_id=selected_comp, top_k=3)
        top_entry = hits[0][1] if hits else None
        citations = []
        for _, h in hits:
            if h.get("source_title"):
                citations.append({
                    "doc_id": h["doc_id"],
                    "title": h["source_title"],
                    "url": h["source_url"],
                })

        # Optional server-side generative LLM hook (env-configured only, never hardcoded)
        llm_answer = self._try_optional_llm(question, hits, lang, active_model, selected_comp)
        if llm_answer:
            ans_text = llm_answer
            source_mode = "generative_llm"
        elif top_entry:
            ans_text = top_entry["content_te"] if lang == "te" else top_entry["content_en"]
            source_mode = "local_retrieval"
        else:
            ans_text = (
                "No verified entry matched that question yet. Try asking about the active module's parts or functions."
                if lang == "en"
                else "ఆ ప్రశ్నకు సరిపోయే ధృవీకరించబడిన సమాచారం కనుగొనబడలేదు. దయచేసి ప్రస్తుత మాడ్యూల్ భాగాల గురించి అడగండి."
            )
            source_mode = "local_retrieval"

        cmd = self.infer_safe_command(question, active_model, top_entry)
        if cmd and cmd.get("action") not in ALLOWED_ACTIONS:
            cmd = None

        return {
            "answer": ans_text,
            "language": lang,
            "source_mode": source_mode,
            "citations": citations,
            "command": cmd,
            "model_context": active_model,
            "component_context": selected_comp,
            "matched_doc_id": top_entry["doc_id"] if top_entry else None,
        }

    def _try_optional_llm(
        self,
        question: str,
        hits: List[Tuple[float, Dict[str, Any]]],
        lang: str,
        active_model: str,
        selected_comp: str,
    ) -> Optional[str]:
        provider = os.getenv("VCXR_LLM_PROVIDER", "").strip().lower()
        api_key = os.getenv("VCXR_LLM_API_KEY", "").strip()
        if not provider or not api_key:
            return None
        # Only attempt HTTP call when explicitly configured by user environment variables
        import urllib.request

        context_lines = [
            f"- [{h['doc_id']}] {h['title_en']}: {h['content_en']}"
            for _, h in hits
        ]
        system_prompt = (
            "You are the VisionCards XR educational tutor. Answer concisely (2-4 sentences) "
            f"strictly grounded in the provided verified notes. Reply in {'Telugu' if lang == 'te' else 'English'}. "
            "Never claim clinical diagnosis. Active module: "
            f"{active_model or 'none'}, selected part: {selected_comp or 'none'}."
        )
        user_msg = "Verified notes:\n" + "\n".join(context_lines) + f"\n\nStudent question: {question}"

        try:
            if provider in ("openai", "groq", "openai-compatible"):
                default_url = (
                    "https://api.groq.com/openai/v1/chat/completions"
                    if provider == "groq"
                    else "https://api.openai.com/v1/chat/completions"
                )
                default_model = "llama-3.1-8b-instant" if provider == "groq" else "gpt-4o-mini"
                model = os.getenv("VCXR_LLM_MODEL", default_model)
                body = json.dumps({
                    "model": model,
                    "messages": [
                        {"role": "system", "content": system_prompt},
                        {"role": "user", "content": user_msg},
                    ],
                    "max_tokens": 240,
                    "temperature": 0.2,
                }).encode("utf-8")
                req = urllib.request.Request(
                    os.getenv("VCXR_LLM_BASE_URL", default_url),
                    data=body,
                    headers={"Authorization": f"Bearer {api_key}", "Content-Type": "application/json"},
                    method="POST",
                )
                with urllib.request.urlopen(req, timeout=14) as resp:
                    data = json.loads(resp.read().decode("utf-8"))
                    return data["choices"][0]["message"]["content"].strip()

            if provider == "gemini":
                model = os.getenv("VCXR_LLM_MODEL", "gemini-2.0-flash")
                url = os.getenv(
                    "VCXR_LLM_BASE_URL",
                    f"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={api_key}",
                )
                body = json.dumps({
                    "systemInstruction": {"parts": [{"text": system_prompt}]},
                    "contents": [{"role": "user", "parts": [{"text": user_msg}]}],
                    "generationConfig": {"maxOutputTokens": 240, "temperature": 0.2},
                }).encode("utf-8")
                req = urllib.request.Request(
                    url,
                    data=body,
                    headers={"Content-Type": "application/json"},
                    method="POST",
                )
                with urllib.request.urlopen(req, timeout=14) as resp:
                    data = json.loads(resp.read().decode("utf-8"))
                    parts = data["candidates"][0]["content"]["parts"]
                    return "".join(p.get("text", "") for p in parts).strip()
        except Exception:
            # Always gracefully fall back to verified local RAG retrieval
            return None
        return None
