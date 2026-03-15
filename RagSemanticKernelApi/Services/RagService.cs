using System.Text;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

public class RagService
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly VectorStore _vectorStore;
    private readonly Kernel _kernel;
    private readonly ChatHistory _history = new ChatHistory();

    public RagService(
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        VectorStore vectorStore,
        Kernel kernel)
    {
        _embeddingGenerator = embeddingGenerator;
        _vectorStore = vectorStore;
        _kernel = kernel;
    }

    public async Task<string> AskAsync(AskRequest request)
    {
        var collection = _vectorStore.GetCollection<Guid, DocumentChunk>("documents");

        // Add user question to history
        _history.AddUserMessage(request.Question);

        // 1️⃣ Embed question
        var embeddings = await _embeddingGenerator.GenerateAsync(request.Question);
        var questionVector = embeddings.Vector;

        // var options = new VectorSearchOptions<DocumentChunk>
        // {
        //     Filter = r => r.DocumentName == request.DocumentName
        // };

        // 2️⃣ Vector similarity search
        var results = collection.SearchAsync(questionVector, top: 5);

        var contextBuilder = new StringBuilder();

        await foreach (var result in results)
        {
            contextBuilder.AppendLine(result.Record.Text);
        }

        var context = contextBuilder.ToString();

        // 3️⃣ Build RAG prompt
        var prompt = BuildPrompt(context, request.Question);

        _history.AddSystemMessage(prompt);

        var chatCompletion = _kernel.GetRequiredService<IChatCompletionService>();

        var response = await chatCompletion.GetChatMessageContentAsync(_history);

        var answer = response.Content;

        _history.AddAssistantMessage(answer);

        return answer;
    }

    private string BuildPrompt(string context, string question)
    {
        var prompt = $"""
        Use ONLY the information relevant to the question.
        Ignore unrelated context.
        Do not involve outside knowledge. You must only
        answer from provided context.If you can't find
        answer then say, I dont know.

        Context:
        {context}

        Question:
        {question}
        """;

        return prompt;
    }
}