using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SlothOS.Api.Controllers;

// GET /api/health - shows that Vue can reach the API. Delete when you have real endpoints.
[ApiController]
[Route("api/health")]
[AllowAnonymous]
public class HealthController : ControllerBase
{
    [HttpGet]
    public object Get() => new { status = "ok", time = DateTime.UtcNow };
}
