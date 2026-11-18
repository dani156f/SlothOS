using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SlothOS.Api.Data;

namespace SlothOS.Api.Features.Notes;

[ApiController]
[Route("api/notes")]
public class NotesController(AppDbContext db, UserManager<AppUser> userManager) : ControllerBase
{
    public record NoteRequest(
        [Required, MaxLength(120)] string Title,
        [Required, MaxLength(4000)] string Body,
        [AllowedValues(NoteTones.Mint, NoteTones.Lilac, NoteTones.Sand, NoteTones.Sky)] string Tone = NoteTones.Mint);

    public record NoteResponse(int Id, string Title, string Body, string Tone, DateTime CreatedAt, DateTime UpdatedAt);

    private string UserId => userManager.GetUserId(User)!;

    private IQueryable<Note> MyNotes => db.Notes.Where(n => n.UserId == UserId);

    // GET /api/notes
    [HttpGet]
    public async Task<List<NoteResponse>> List() =>
        await MyNotes
            .OrderByDescending(n => n.UpdatedAt)
            .Select(n => new NoteResponse(n.Id, n.Title, n.Body, n.Tone, n.CreatedAt, n.UpdatedAt))
            .ToListAsync();

    // POST /api/notes
    [HttpPost]
    public async Task<ActionResult<NoteResponse>> Create(NoteRequest request)
    {
        Note note = new()
        {
            UserId = UserId,
            Title = request.Title.Trim(),
            Body = request.Body.Trim(),
            Tone = request.Tone,
        };

        db.Notes.Add(note);
        await db.SaveChangesAsync();

        return new NoteResponse(note.Id, note.Title, note.Body, note.Tone, note.CreatedAt, note.UpdatedAt);
    }

    // PUT /api/notes/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<NoteResponse>> Update(int id, NoteRequest request)
    {
        Note? note = await MyNotes.SingleOrDefaultAsync(n => n.Id == id);
        if (note is null)
        {
            return NotFound();
        }

        note.Title = request.Title.Trim();
        note.Body = request.Body.Trim();
        note.Tone = request.Tone;
        note.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        return new NoteResponse(note.Id, note.Title, note.Body, note.Tone, note.CreatedAt, note.UpdatedAt);
    }

    // DELETE /api/notes/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int deleted = await MyNotes.Where(n => n.Id == id).ExecuteDeleteAsync();
        return deleted == 0 ? NotFound() : NoContent();
    }
}
