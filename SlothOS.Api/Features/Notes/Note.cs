namespace SlothOS.Api.Features.Notes;

public class Note
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public string Tone { get; set; } = NoteTones.Mint;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public static class NoteTones
{
    public const string Mint = "mint";
    public const string Lilac = "lilac";
    public const string Sand = "sand";
    public const string Sky = "sky";
}
