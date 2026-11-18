using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SlothOS.Api.Data;

namespace SlothOS.Api.Features.Tasks;

[ApiController]
[Route("api/tasks")]
public class TasksController(AppDbContext db, UserManager<AppUser> userManager) : ControllerBase
{
    public record CreateTaskRequest(
        [Required, MaxLength(180)] string Title,
        [AllowedValues(TaskPriorities.Low, TaskPriorities.Medium, TaskPriorities.High)] string Priority = TaskPriorities.Medium);

    public record UpdateTaskRequest(bool Completed);

    public record TaskResponse(int Id, string Title, string Priority, bool Completed, DateTime? CompletedAt, DateTime CreatedAt);

    private string UserId => userManager.GetUserId(User)!;

    private IQueryable<TaskItem> MyTasks => db.Tasks.Where(t => t.UserId == UserId);

    private static TaskResponse ToResponse(TaskItem t) =>
        new(t.Id, t.Title, t.Priority, t.Completed, t.CompletedAt, t.CreatedAt);

    // GET /api/tasks - open tasks first, newest first
    [HttpGet]
    public async Task<List<TaskResponse>> List() =>
        await MyTasks
            .OrderBy(t => t.Completed)
            .ThenByDescending(t => t.CreatedAt)
            .Select(t => new TaskResponse(t.Id, t.Title, t.Priority, t.Completed, t.CompletedAt, t.CreatedAt))
            .ToListAsync();

    // POST /api/tasks
    [HttpPost]
    public async Task<ActionResult<TaskResponse>> Create(CreateTaskRequest request)
    {
        TaskItem task = new()
        {
            UserId = UserId,
            Title = request.Title.Trim(),
            Priority = request.Priority,
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        return ToResponse(task);
    }

    // PATCH /api/tasks/5 - marks a task done or not done
    [HttpPatch("{id:int}")]
    public async Task<ActionResult<TaskResponse>> Update(int id, UpdateTaskRequest request)
    {
        TaskItem? task = await MyTasks.SingleOrDefaultAsync(t => t.Id == id);
        if (task is null)
        {
            return NotFound();
        }

        task.Completed = request.Completed;
        task.CompletedAt = request.Completed ? DateTime.UtcNow : null;

        await db.SaveChangesAsync();

        return ToResponse(task);
    }

    // DELETE /api/tasks/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        int deleted = await MyTasks.Where(t => t.Id == id).ExecuteDeleteAsync();
        return deleted == 0 ? NotFound() : NoContent();
    }
}
