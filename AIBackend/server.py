"""
VisionCards XR — Zero-Dependency Local AI Tutor HTTP Server
Runs immediately on Python 3.12 stdlib with no extra pip installs required.
Exposes:
  GET  /health
  GET  /actions/allowlist
  POST /ask
"""

from __future__ import annotations

import json
import os
from http.server import BaseHTTPRequestHandler, HTTPServer

from retriever import ALLOWED_ACTIONS, KnowledgeRetriever

RETRIEVER = KnowledgeRetriever()


class TutorHandler(BaseHTTPRequestHandler):
    def _send_json(self, code: int, obj: dict) -> None:
        raw = json.dumps(obj, ensure_ascii=False).encode("utf-8")
        self.send_response(code)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Access-Control-Allow-Origin", "*")
        self.send_header("Access-Control-Allow-Methods", "GET, POST, OPTIONS")
        self.send_header("Access-Control-Allow-Headers", "Content-Type")
        self.send_header("Content-Length", str(len(raw)))
        self.end_headers()
        self.wfile.write(raw)

    def do_OPTIONS(self) -> None:  # noqa: N802
        self._send_json(200, {"ok": True})

    def do_GET(self) -> None:  # noqa: N802
        if self.path.startswith("/health"):
            llm_enabled = bool(os.getenv("VCXR_LLM_PROVIDER") and os.getenv("VCXR_LLM_API_KEY"))
            self._send_json(200, {
                "status": "ok",
                "service": "VisionCards XR AI Tutor",
                "kb_entries": len(RETRIEVER.entries),
                "source_mode": "generative_llm" if llm_enabled else "local_retrieval",
            })
        elif self.path.startswith("/actions/allowlist"):
            self._send_json(200, {"allowed_actions": sorted(ALLOWED_ACTIONS)})
        else:
            self._send_json(404, {"error": "Not found"})

    def _authorized(self) -> bool:
        expected = os.getenv("VCXR_API_TOKEN", "").strip()
        if not expected:
            return True
        auth = self.headers.get("Authorization", "").strip()
        return auth == f"Bearer {expected}"

    def do_POST(self) -> None:  # noqa: N802
        if not self.path.startswith("/ask"):
            self._send_json(404, {"error": "Not found"})
            return
        if not self._authorized():
            self._send_json(401, {"error": "Unauthorized"})
            return
        try:
            length = int(self.headers.get("Content-Length", "0"))
            raw = self.rfile.read(length).decode("utf-8") if length > 0 else "{}"
            payload = json.loads(raw)
        except Exception as ex:
            self._send_json(400, {"error": f"Invalid JSON: {ex}"})
            return
        result = RETRIEVER.answer(payload)
        self._send_json(200, result)

    def log_message(self, format: str, *args) -> None:  # silence noisy logs
        print(f"[VCXR-AI] {format % args}")


def main() -> None:
    host = os.getenv("VCXR_AI_HOST", "127.0.0.1")
    port = int(os.getenv("VCXR_AI_PORT", "8088"))
    server = HTTPServer((host, port), TutorHandler)
    print(f"[VCXR-AI] Listening on http://{host}:{port} ({len(RETRIEVER.entries)} verified KB entries)")
    server.serve_forever()


if __name__ == "__main__":
    main()
