using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace Basket.Api.Controllers;

[ApiVersion("3.0")]
[Route("api/[controller]")]
[ApiController]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Version 3 is running.");
    }
}
