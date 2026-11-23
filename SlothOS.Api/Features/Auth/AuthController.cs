using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SlothOS.Api.Data;

namespace SlothOS.Api.Features.Auth;

[ApiController]
[Route("api/auth")]
public class AuthController(
    AppDbContext db,
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : ControllerBase
{
    public record RegisterRequest(
        [Required] string InviteKey,
        [Required, EmailAddress, MaxLength(256)] string Email,
        [Required, MaxLength(100)] string DisplayName,
        [Required, MaxLength(128)] string Password);

    public record LoginRequest(
        [Required] string Email,
        [Required] string Password);

    public record UserResponse(string Email, string DisplayName, bool IsAdmin, List<string> DisabledTools);

    // POST /api/auth/register
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        DateTime now = DateTime.UtcNow;
        string keyHash = InviteKey.Hash(request.InviteKey);

        await using var transaction = await db.Database.BeginTransactionAsync();

        InviteKey? invite = await db.InviteKeys.SingleOrDefaultAsync(i =>
            i.KeyHash == keyHash && i.UsedAt == null && i.ExpiresAt > now);

        if (invite is null)
        {
            return InvalidInvite();
        }

        AppUser user = new()
        {
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            DisplayName = request.DisplayName.Trim(),
        };

        IdentityResult created = await userManager.CreateAsync(user, request.Password);
        if (!created.Succeeded)
        {
            foreach (IdentityError error in created.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }
            return ValidationProblem(ModelState);
        }

        if (invite.GrantsAdmin)
        {
            await userManager.AddToRoleAsync(user, AppRoles.Admin);
        }

        // Only succeeds if no one else used the key in the meantime
        int claimed = await db.InviteKeys
            .Where(i => i.Id == invite.Id && i.UsedAt == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(i => i.UsedAt, now)
                .SetProperty(i => i.UsedByUserId, user.Id));

        if (claimed == 0)
        {
            return InvalidInvite();
        }

        await transaction.CommitAsync();

        await signInManager.SignInAsync(user, isPersistent: true);
        return Ok(await ToResponse(user));
    }

    // POST /api/auth/login
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        Microsoft.AspNetCore.Identity.SignInResult result = await signInManager.PasswordSignInAsync(
            request.Email.Trim(), request.Password, isPersistent: true, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            return Problem("Too many failed attempts. Try again in 15 minutes.", statusCode: StatusCodes.Status423Locked);
        }

        if (!result.Succeeded)
        {
            return Problem("Wrong email or password.", statusCode: StatusCodes.Status401Unauthorized);
        }

        AppUser user = (await userManager.FindByEmailAsync(request.Email.Trim()))!;
        return Ok(await ToResponse(user));
    }

    // POST /api/auth/logout
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return NoContent();
    }

    // GET /api/auth/me - 401 when not signed in
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        AppUser? user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }
        return Ok(await ToResponse(user));
    }

    private async Task<UserResponse> ToResponse(AppUser user) =>
        new(user.Email!, user.DisplayName, await userManager.IsInRoleAsync(user, AppRoles.Admin), user.DisabledTools);

    private ObjectResult InvalidInvite() =>
        Problem("The invite key is invalid, expired or already used.", statusCode: StatusCodes.Status400BadRequest);
}
