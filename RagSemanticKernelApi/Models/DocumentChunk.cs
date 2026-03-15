using Microsoft.Extensions.VectorData;

public class DocumentChunk
{
    [VectorStoreKey]
    public Guid Id { get; set; }
    [VectorStoreData]
    public string Text { get; set; }
    [VectorStoreData]
    public string DocumentName { get; set; }
    [VectorStoreVector(1536)]
    public ReadOnlyMemory<float> Embedding { get; set; }
}