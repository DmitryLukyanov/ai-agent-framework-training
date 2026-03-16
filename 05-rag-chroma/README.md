# 5. RAG with Chroma

**Showcase:** Add short docs to **Chroma**, embed the query, retrieve relevant chunks, then ask the model with that context. You see the agent answer "What is the return policy?" from the retrieved text.

- **src**: Console app — ChromaDB.Client, OpenAI embeddings (REST), Chroma Add/Query, then agent with context in the prompt.
- **tests**: Empty; add tests as needed.

## Configure and run Chroma

Chroma is the vector database used for RAG. Run it locally (e.g. with Docker), then point the app at it.

### 1. Prerequisites

- **Docker** installed and running ([Install Docker](https://docs.docker.com/get-docker/)).
- **OpenAI API key** for embeddings and the chat model (`OPENAI_API_KEY`).

### 2. Start Chroma

From a terminal, run Chroma in a container:

```bash
docker run -d --name chroma -p 8000:8000 chromadb/chroma
```

- `-d` runs the container in the background.
- `-p 8000:8000` exposes Chroma’s API on port 8000.
- To stop later: `docker stop chroma`. To remove: `docker rm chroma`.

Check that it’s up:

```bash
curl http://localhost:8000/api/v1/heartbeat
```

You should get a response with a timestamp (e.g. `{"nanosecond heartbeat":...}`).

### 3. Environment variables

Set these before running the app:

| Variable | Required | Default | Description |
|----------|----------|---------|-------------|
| `OPENAI_API_KEY` | Yes | — | OpenAI API key (embeddings + chat). |
| `CHROMA_URI` | No | `http://localhost:8000/api/v1` | Chroma base URL (no trailing slash). |
| `OPENAI_CHAT_MODEL_NAME` | No | `gpt-4o-mini` | Chat model for the agent. |
| `OPENAI_EMBEDDING_MODEL` | No | `text-embedding-3-small` | Model used for embeddings. |

**Example (PowerShell):**

```powershell
$env:OPENAI_API_KEY = "your-openai-key"
# Optional if Chroma is on localhost:8000
$env:CHROMA_URI = "http://localhost:8000/api/v1"
```

**Example (bash):**

```bash
export OPENAI_API_KEY=your-openai-key
export CHROMA_URI=http://localhost:8000/api/v1
```

### 4. Run the sample

From the repo root:

```bash
cd 05-rag-chroma/src
dotnet run
```

The app will create a collection, add two sample documents, embed the question "What is the return policy?", query Chroma, and run the agent with the retrieved context. You should see the agent’s answer in the console.
