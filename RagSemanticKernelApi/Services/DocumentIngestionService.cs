using Microsoft.Extensions.VectorData;
using Microsoft.Extensions.AI;

public class DocumentIngestionService
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly VectorStore _vectorStore;

    public DocumentIngestionService(
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        VectorStore vectorStore)
    {
        _embeddingGenerator = embeddingGenerator;
        _vectorStore = vectorStore;
    }

    public async Task IngestAsync(string text, string documentName)
    {
        //request a collection with collection name
        var collection = _vectorStore.GetCollection<Guid, DocumentChunk>("documents");

        await collection.EnsureCollectionExistsAsync();

        var chunks = ChunkText(text, 500, 100);

        foreach (var chunk in chunks)
        {
            var embedding = await _embeddingGenerator.GenerateAsync(chunk);

            var record = new DocumentChunk
            {
                Id = Guid.NewGuid(),
                Text = chunk,
                DocumentName = documentName,
                Embedding = embedding.Vector
            };

            await collection.UpsertAsync(record);
        }
    }

    private List<string> ChunkText(string text, int chunkSize, int overlap)
    {
        var chunks = new List<string>();

        int start = 0;

        while (start < text.Length)
        {
            int length = Math.Min(chunkSize, text.Length - start);

            chunks.Add(text.Substring(start, length));

            start += chunkSize - overlap;
        }

        return chunks;
    }
}