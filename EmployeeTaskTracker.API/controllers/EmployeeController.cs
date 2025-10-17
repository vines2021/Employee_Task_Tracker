using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeTaskTracker.API.Data;
using EmployeeTaskTracker.API.Models;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeTaskTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Employee")]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        // Get tasks assigned to a user (employee)
        [HttpGet("my-tasks/{userId}")]
        public async Task<IActionResult> GetMyTasks(int userId)
        {
            var tasks = await _context.TaskItems
                .Where(t => t.AssignedToUserId == userId)
                .Include(t => t.AssignedByUser)
                .ToListAsync();

            var result = tasks.Select(t => new
            {
                t.Id,
                t.Title,
                t.Description,
                t.Progress,
                AssignedBy = t.AssignedByUser.Username
            });

            return Ok(result);
        }

        // Update progress of a task
        [HttpPut("update-progress/{taskId}")]
        public async Task<IActionResult> UpdateProgress(int taskId, [FromQuery] string progress)
        {
            var task = await _context.TaskItems.FindAsync(taskId);
            if (task == null) return NotFound("Task not found.");

            task.Progress = progress;
            await _context.SaveChangesAsync();

            return Ok("Progress updated.");
        }
    }
}