using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/ask")]
public class AskController : ControllerBase
{
    private readonly RagService _ragService;
    public AskController(RagService ragService)
    {
        _ragService = ragService;
    }

    [HttpPost]
    public async Task<IActionResult> Ask([FromBody] AskRequest request)
    {
        var answer = await _ragService.AskAsync(request);

        return Ok(answer);
    }
}