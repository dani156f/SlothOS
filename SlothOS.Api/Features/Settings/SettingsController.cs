using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SlothOS.Api.Data;

namespace SlothOS.Api.Features.Settings;

[ApiController]
[Route("api/settings")]
public class SettingsController(UserManager<AppUser> userManager) : ControllerBase
{
    private static readonly string[] ToolIds = ["notes", "tasks", "vault"];

    public record ToolsRequest(List<string> DisabledTools);

    // PUT /api/settings/tools
    [HttpPut("tools")]
    public async Task<IActionResult> UpdateTools(ToolsRequest request)
    {
        AppUser? user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        List<string> unknown = request.DisabledTools.Except(ToolIds).ToList();
        if (unknown.Count > 0)
        {
            return Problem($"Unknown tools: {string.Join(", ", unknown)}", statusCode: StatusCodes.Status400BadRequest);
        }

        user.DisabledTools = request.DisabledTools.Distinct().ToList();
        await userManager.UpdateAsync(user);

        return Ok(user.DisabledTools);
    }
}
