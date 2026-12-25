# VisionCards XR — AI Tutor Knowledge Base (RAG-Ready)

This directory contains verified, bilingual (**English & Telugu**) educational documents and frequently asked questions prepared for **future Retrieval-Augmented Generation (RAG)** integration inside VisionCards XR.

> **Status Notice:** No paid LLM API, vector database, or live chatbot backend is implemented yet. Zero API keys or credentials are stored in this repository.

## Structure

Each finalized module has three synchronized files generated reproducibly from `LearningContent/`:

| File | Purpose |
|---|---|
| `knowledge.md` | Human-readable, chunkable Markdown with frontmatter metadata and component headings |
| `knowledge.json` | Structured documents annotated with `doc_id`, `card_id`, `module_id`, `component_id`, and source citations |
| `faqs.json` | 15 verified student questions and answers per module (**75 total**), bilingual EN/TE |

Master manifest: [`index.json`](./index.json)

## Recommended Future RAG Indexing Strategy

1. **Chunking:** Index each entry in `documents[]` and `faqs[]` individually so retrieval stays cleanly scoped to a single `component_id` or question.
2. **Metadata Filtering:** Filter vector search by `module_id` (derived from the scanned physical card ID `VC-001`–`VC-005`) and optionally `component_id` (when a student points at a 3D mesh in Quest 3).
3. **Citation Enforcement:** Require the future tutor backend to cite `source_title` and `source_url` from retrieved chunks and abstain when similarity falls below threshold.
4. **Regeneration:** Whenever `LearningContent/` is updated, re-run:
   ```bash
   python3 EducationalCards/scripts/build_ai_knowledge_base.py
   ```
