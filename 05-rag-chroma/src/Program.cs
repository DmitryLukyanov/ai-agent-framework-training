// Topic 5: RAG with Chroma
// Store documents in Chroma, embed with OpenAI, retrieve relevant chunks, then ask the model.
// Run Chroma first: docker run -p 8000:8000 chromadb/chroma

using ChromaDB.Client;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;
using System.Net.Http.Json;
using System.Text.Json;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("Set OPENAI_API_KEY.");
string chromaUri = Environment.GetEnvironmentVariable("CHROMA_URI") ?? "http://localhost:8000/api/v1";
string model = Environment.GetEnvironmentVariable("OPENAI_CHAT_MODEL_NAME") ?? "gpt-4o-mini";
string embedModel = Environment.GetEnvironmentVariable("OPENAI_EMBEDDING_MODEL") ?? "text-embedding-3-small";

// OpenAI embedding helper (simple REST call)
async Task<float[]> GetEmbeddingAsync(string text, CancellationToken ct = default)
{
    using var http = new HttpClient();
    http.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
    var body = new { input = text, model = embedModel };
    var resp = await http.PostAsJsonAsync("https://api.openai.com/v1/embeddings", body, ct);
    resp.EnsureSuccessStatusCode();
    var json = await resp.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
    return json.GetProperty("data")[0].GetProperty("embedding").EnumerateArray().Select(e => (float)e.GetDouble()).ToArray();
}

// Chroma client and collection
var chromaConfig = new ChromaConfigurationOptions(uri: chromaUri.TrimEnd('/') + "/");
using var chromaHttp = new HttpClient();
var chroma = new ChromaClient(chromaConfig, chromaHttp);
var collectionMeta = await chroma.GetOrCreateCollection("rag-docs");
var collectionClient = new ChromaCollectionClient(collectionMeta, chromaConfig, chromaHttp);

// Sample documents
var docs = new List<string> { "Contoso refunds: 30 days, unused, original packaging.", "Shipping: free over $50, 3-5 business days." };
var ids = new List<string> { "doc-1", "doc-2" };
var docEmbeddings = new List<ReadOnlyMemory<float>>();
foreach (var doc in docs)
{
    docEmbeddings.Add(new ReadOnlyMemory<float>(await GetEmbeddingAsync(doc)));
}
await collectionClient.Add(ids, docEmbeddings);

// Query: embed question, search Chroma, then call GPT with context
string question = "What is the return policy?";
float[] queryEmbedding = await GetEmbeddingAsync(question);
var results = await collectionClient.Query([new ReadOnlyMemory<float>(queryEmbedding)], nResults: 2, include: ChromaQueryInclude.Documents);
var firstResult = results?.FirstOrDefault();
string context = firstResult != null ? string.Join("\n", firstResult.Select(e => e.Document ?? "")) : "";
if (string.IsNullOrWhiteSpace(context))
    context = string.Join("\n", docs); // fallback if documents not returned from Chroma

var agent = new OpenAIClient(apiKey).GetChatClient(model).AsAIAgent(
    instructions: "Answer using only the context below. Be brief.",
    name: "RAG");
var response = await agent.RunAsync($"Context:\n{context}\n\nQuestion: {question}");
Console.WriteLine(response.Text);
