using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;

[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    private readonly Kernel _kernel;

    public TestController(Kernel kernel)
    {
        _kernel = kernel;
    }

    [HttpGet]
    public string Test()
    {
        return "Semantic Kernel configured successfully";
    }
}