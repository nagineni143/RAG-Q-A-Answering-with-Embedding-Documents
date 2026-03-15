using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/documents")]
public class DocumentsController : ControllerBase
{
    private readonly DocumentIngestionService _service;
    public DocumentsController(DocumentIngestionService service)
    {
        _service = service;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        using var reader = new StreamReader(file.OpenReadStream());

        var text = await reader.ReadToEndAsync();
        var documentName = Path.GetFileNameWithoutExtension(file.FileName)
                            .ToLower()
                            .Replace(" ", "-");

        await _service.IngestAsync(text, documentName);

        return Ok($"Document ingested successfully: {documentName}");
    }
}