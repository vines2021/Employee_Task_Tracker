using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using EmployeeTaskTracker.API.Data;
using EmployeeTaskTracker.API.Models;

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

        [HttpGet("my-tasks")]
        public async Task<IActionResult> GetMyTasks()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized("User ID not found in token.");

            int userId = int.Parse(userIdClaim.Value);

            var employeeId = await _context.Employees
                .Where(e => e.UserId == userId)
                .Select(e => e.Id)
                .FirstOrDefaultAsync();

            var tasks = await _context.TaskItems
                .Where(t => t.AssignedToEmployeeId == employeeId)
                .Include(t => t.AssignedByManager)
                .ThenInclude(m => m.User)
                .ToListAsync();

            var result = tasks.Select(t => new
            {
                t.Id,
                t.Title,
                t.Description,
                t.Progress,
                AssignedBy = t.AssignedByManager.User.Email
            });

            return Ok(result);
        }

        [HttpPut("update-progress/{taskId}")]
        public async Task<IActionResult> UpdateProgress(int taskId, string progress)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized("User ID not found in token.");

            int userId = int.Parse(userIdClaim.Value);

            var employeeId = await _context.Employees
                .Where(e => e.UserId == userId)
                .Select(e => e.Id)
                .FirstOrDefaultAsync();

            var task = await _context.TaskItems.FindAsync(taskId);
            if (task == null) return NotFound("Task not found.");

            if (task.AssignedToEmployeeId != employeeId)
                return Unauthorized("You are not assigned to this task.");

            task.Progress = progress;
            await _context.SaveChangesAsync();

            return Ok("Progress updated.");
        }
    }
}