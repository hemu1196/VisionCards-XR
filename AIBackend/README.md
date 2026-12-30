# VisionCards XR — AI Tutor Backend (`AIBackend/`)

Context-aware educational RAG service built directly on top of `AIKnowledgeBase/` (**61 documents + 75 FAQs = 136 verified entries**, English + Telugu).

## Quick Start (Zero Extra Installs)
```powershell
python D:\VisionCards-XR\AIBackend\server.py
```
Serves on `http://127.0.0.1:8088`:
- `GET /health` — KB entry count and active `source_mode` (`local_retrieval` or `generative_llm`)
- `GET /actions/allowlist` — safe Unity interaction command allowlist
- `POST /ask` — accepts `{studentQuestion, activeModelId, selectedStructureId, preferredLanguage}` and returns `{answer, language, source_mode, citations, command}`

## Optional FastAPI Mode
```powershell
pip install -r D:\VisionCards-XR\AIBackend\requirements.txt
uvicorn app:app --host 127.0.0.1 --port 8088
```

## Optional Generative LLM Mode
Copy `.env.example` to `.env` (never commit `.env`!) and export `VCXR_LLM_PROVIDER=openai` and `VCXR_LLM_API_KEY=<your-key>`. If unset or unreachable, the server automatically falls back to verified `local_retrieval` mode and reports the exact `source_mode` honestly.

## Safety Guarantees
- Zero API keys stored in Unity builds or Git.
- Every returned `command` is validated against `ALLOWED_ACTIONS` matching Unity's `AnatomyAIActionValidator`.
- Never executes arbitrary code.

## Verification
```powershell
python D:\VisionCards-XR\AIBackend\test_backend.py
```
