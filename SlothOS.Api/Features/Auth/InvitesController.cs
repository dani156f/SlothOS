using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SlothOS.Api.Data;

namespace SlothOS.Api.Features.Auth;

[ApiController]
[Route("api/invites")]
[Authorize(Roles = AppRoles.Admin)]
public class InvitesController(AppDbContext db, UserManager<AppUser> userManager) : ControllerBase
{
    public record CreateInviteRequest([MaxLength(200)] string? Note, [Range(1, 30)] int ValidDays = 7);

    public record InviteResponse(int Id, string? Note, DateTime CreatedAt, DateTime ExpiresAt, DateTime? UsedAt, string? UsedBy);

    // GET /api/invites
    [HttpGet]
    public async Task<List<InviteResponse>> List() =>
        await db.InviteKeys
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new InviteResponse(
                i.Id, i.Note, i.CreatedAt, i.ExpiresAt, i.UsedAt,
                db.Users.Where(u => u.Id == i.UsedByUserId).Select(u => u.Email).FirstOrDefault()))
            .ToListAsync();

    // POST /api/invites - the response is the only time the key is visible
    [HttpPost]
    public async Task<IActionResult> Create(CreateInviteRequest request)
    {
        string key = InviteKey.NewKey();

        InviteKey invite = new()
        {
            KeyHash = InviteKey.Hash(key),
            Note = request.Note,
            CreatedByUserId = userManager.GetUserId(User),
            ExpiresAt = DateTime.UtcNow.AddDays(request.ValidDays),
        };

        db.InviteKeys.Add(invite);
        await db.SaveChangesAsync();

        return Ok(new { invite.Id, Key = key, invite.ExpiresAt });
    }

    // DELETE /api/invites/5 - revokes an unused key
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int deleted = await db.InviteKeys
            .Where(i => i.Id == id && i.UsedAt == null)
            .ExecuteDeleteAsync();

        return deleted == 0 ? NotFound() : NoContent();
    }
}
