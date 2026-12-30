"""
VisionCards XR — FastAPI AI Tutor Endpoint (optional ASGI wrapper)
Run with: uvicorn app:app --host 127.0.0.1 --port 8088
If FastAPI is not installed, run `python server.py` instead (zero dependencies).
"""

from __future__ import annotations

import os
from typing import Any, Dict

from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware

from retriever import ALLOWED_ACTIONS, KnowledgeRetriever

app = FastAPI(title="VisionCards XR AI Tutor", version="1.0.0")
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_methods=["GET", "POST", "OPTIONS"],
    allow_headers=["*"],
)
retriever = KnowledgeRetriever()


@app.get("/health")
def health() -> Dict[str, Any]:
    llm_enabled = bool(os.getenv("VCXR_LLM_PROVIDER") and os.getenv("VCXR_LLM_API_KEY"))
    return {
        "status": "ok",
        "service": "VisionCards XR AI Tutor (FastAPI)",
        "kb_entries": len(retriever.entries),
        "source_mode": "generative_llm" if llm_enabled else "local_retrieval",
    }


@app.get("/actions/allowlist")
def allowlist() -> Dict[str, Any]:
    return {"allowed_actions": sorted(ALLOWED_ACTIONS)}


@app.post("/ask")
def ask(payload: Dict[str, Any]) -> Dict[str, Any]:
    return retriever.answer(payload)
