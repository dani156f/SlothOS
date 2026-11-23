using Microsoft.AspNetCore.Identity;

namespace SlothOS.Api.Data;

public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<string> DisabledTools { get; set; } = [];
}
