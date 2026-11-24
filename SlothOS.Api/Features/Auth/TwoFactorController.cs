using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SlothOS.Api.Data;

namespace SlothOS.Api.Features.Auth;

// Two-step verification with an authenticator app, managed from Settings
[ApiController]
[Route("api/auth/2fa")]
public class TwoFactorController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : ControllerBase
{
    private const string Issuer = "Sloth OS";
    private const int RecoveryCodeCount = 10;

    public record StatusResponse(bool Enabled, int RecoveryCodesLeft);
    public record SetupResponse(string SharedKey, string AuthenticatorUri);
    public record CodeRequest([Required, MaxLength(32)] string Code);
    public record RecoveryCodesResponse(IEnumerable<string> RecoveryCodes);

    // GET /api/auth/2fa
    [HttpGet]
    public async Task<IActionResult> Status()
    {
        AppUser? user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        return Ok(new StatusResponse(
            await userManager.GetTwoFactorEnabledAsync(user),
            await userManager.CountRecoveryCodesAsync(user)));
    }

    // POST /api/auth/2fa/setup - creates a new key to add to the authenticator app
    [HttpPost("setup")]
    public async Task<IActionResult> Setup()
    {
        AppUser? user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        if (await userManager.GetTwoFactorEnabledAsync(user))
        {
            return Problem("Two-step verification is already on.", statusCode: StatusCodes.Status409Conflict);
        }

        await userManager.ResetAuthenticatorKeyAsync(user);
        await signInManager.RefreshSignInAsync(user);

        string key = (await userManager.GetAuthenticatorKeyAsync(user))!;
        string uri = $"otpauth://totp/{Uri.EscapeDataString($"{Issuer}:{user.Email}")}" +
            $"?secret={key}&issuer={Uri.EscapeDataString(Issuer)}&digits=6";

        return Ok(new SetupResponse(FormatKey(key), uri));
    }

    // POST /api/auth/2fa/enable - turns it on once a code from the app checks out
    [HttpPost("enable")]
    public async Task<IActionResult> Enable(CodeRequest request)
    {
        AppUser? user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        if (await userManager.GetTwoFactorEnabledAsync(user))
        {
            return Problem("Two-step verification is already on.", statusCode: StatusCodes.Status409Conflict);
        }

        if (await userManager.GetAuthenticatorKeyAsync(user) is null || !await IsValidCode(user, request.Code))
        {
            return InvalidCode();
        }

        await userManager.SetTwoFactorEnabledAsync(user, true);
        IEnumerable<string>? codes = await userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, RecoveryCodeCount);

        // Changing 2FA updates the security stamp, so the cookie is reissued to stay signed in
        await signInManager.RefreshSignInAsync(user);

        return Ok(new RecoveryCodesResponse(codes!));
    }

    // POST /api/auth/2fa/disable - needs a current code from the app
    [HttpPost("disable")]
    public async Task<IActionResult> Disable(CodeRequest request)
    {
        AppUser? user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        if (!await IsValidCode(user, request.Code))
        {
            return InvalidCode();
        }

        await userManager.SetTwoFactorEnabledAsync(user, false);
        await userManager.ResetAuthenticatorKeyAsync(user);
        await userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 0);
        await signInManager.RefreshSignInAsync(user);

        return NoContent();
    }

    // POST /api/auth/2fa/recovery-codes - replaces all recovery codes, needs a current code from the app
    [HttpPost("recovery-codes")]
    public async Task<IActionResult> NewRecoveryCodes(CodeRequest request)
    {
        AppUser? user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Unauthorized();
        }

        if (!await userManager.GetTwoFactorEnabledAsync(user))
        {
            return Problem("Two-step verification is off.", statusCode: StatusCodes.Status409Conflict);
        }

        if (!await IsValidCode(user, request.Code))
        {
            return InvalidCode();
        }

        IEnumerable<string>? codes = await userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, RecoveryCodeCount);
        return Ok(new RecoveryCodesResponse(codes!));
    }

    // Removes spaces and dashes people type or paste, e.g. "123 456"
    public static string Clean(string code) => code.Replace(" ", "").Replace("-", "").Trim();

    private Task<bool> IsValidCode(AppUser user, string code) =>
        userManager.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultAuthenticatorProvider, Clean(code));

    // "abcd efgh ..." groups of four, easier to type by hand
    private static string FormatKey(string key) =>
        string.Join(' ', key.ToLowerInvariant().Chunk(4).Select(chunk => new string(chunk)));

    private ObjectResult InvalidCode() =>
        Problem("That code is not valid. Check the time on your phone and try again.", statusCode: StatusCodes.Status400BadRequest);
}
