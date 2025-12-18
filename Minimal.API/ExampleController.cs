using Microsoft.AspNetCore.Mvc;

namespace Minimal.API;

[ApiController]
public class ExampleController : ControllerBase
{
    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok();
    }
}