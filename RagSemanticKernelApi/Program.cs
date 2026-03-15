using Scalar.AspNetCore;
using Microsoft.SemanticKernel;
using Qdrant.Client;

var builder = WebApplication.CreateBuilder(args);

var openAiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
var chatModel = builder.Configuration["OpenAI:ChatModel"];
var embeddingModel = builder.Configuration["OpenAI:EmbeddingModel"];

var kernelBuilder = builder.Services.AddKernel();

kernelBuilder.AddOpenAIChatCompletion(
    modelId: chatModel,
    apiKey: openAiKey
);

#pragma warning disable SKEXP0010
kernelBuilder.AddOpenAIEmbeddingGenerator(
    modelId: embeddingModel,
    apiKey: openAiKey
);

// Configure Qdrant Vector Store
builder.Services.AddQdrantVectorStore(sp =>
{
    return new QdrantClient("localhost", 6334);
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<DocumentIngestionService>();
builder.Services.AddScoped<RagService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Map the endpoint to generate the OpenAPI JSON document (defaults to /openapi/{documentName}.json)
    app.MapOpenApi();
    // Map the Scalar UI to an endpoint (defaults to /scalar)
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();