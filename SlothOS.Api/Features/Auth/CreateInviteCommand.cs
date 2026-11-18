using SlothOS.Api.Data;

namespace SlothOS.Api.Features.Auth;

// dotnet run -- create-invite          -> normal invite
// dotnet run -- create-invite --admin  -> the account created with it becomes admin
public static class CreateInviteCommand
{
    public static async Task RunAsync(IServiceProvider services, bool admin)
    {
        using IServiceScope scope = services.CreateScope();
        AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        string key = InviteKey.NewKey();

        db.InviteKeys.Add(new InviteKey
        {
            KeyHash = InviteKey.Hash(key),
            Note = "Created from the terminal",
            GrantsAdmin = admin,
            ExpiresAt = DateTime.UtcNow.AddDays(1),
        });
        await db.SaveChangesAsync();

        Console.WriteLine();
        Console.WriteLine($"Invite key{(admin ? " (admin)" : "")}: {key}");
        Console.WriteLine("Valid for 24 hours, single use.");
    }
}
