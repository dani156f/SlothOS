using System.Security.Cryptography;
using System.Text;

namespace SlothOS.Api.Features.Auth;

public class InviteKey
{
    public int Id { get; set; }

    // SHA-256 of the key; the key itself is only shown once, when created
    public string KeyHash { get; set; } = "";

    public string? Note { get; set; }
    public bool GrantsAdmin { get; set; }

    public string? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }

    public string? UsedByUserId { get; set; }
    public DateTime? UsedAt { get; set; }

    public static string NewKey() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(24))
            .Replace('+', '-').Replace('/', '_');

    public static string Hash(string key) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key.Trim())));
}
