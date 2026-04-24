using Microsoft.AspNetCore.Mvc;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StatusController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Get()
    {
        return Ok(new
        {
            api = "User Management API",
            version = "1.0.0",
            secured = true,
            middleware = new[]
            {
                "ErrorHandlingMiddleware",
                "AuthenticationMiddleware",
                "LoggingMiddleware"
            }
        });
    }
}
