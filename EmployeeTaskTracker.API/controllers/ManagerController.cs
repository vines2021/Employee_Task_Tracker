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
   [Authorize(Roles = "Manager")]
    public class ManagerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ManagerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("assign-task")]
        public async Task<IActionResult> AssignTask(string title, string description, int employeeId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized("User ID not found in token.");

            int userId = int.Parse(userIdClaim.Value);

            var managerId = await _context.Managers
                .Where(m => m.UserId == userId)
                .Select(m => m.Id)
                .FirstOrDefaultAsync();

            if (managerId == 0)
                return Unauthorized("Manager not found.");

            var task = new TaskItem
            {
                Title = title,
                Description = description,
                Progress = "Not Started",
                AssignedByManagerId = managerId,
                AssignedToEmployeeId = employeeId
            };

            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();

            return Ok("Task assigned successfully.");
        }

        [HttpPut("update-task/{taskId}")]
        public async Task<IActionResult> UpdateTask(int taskId, string title, string description)
        {
            var task = await _context.TaskItems.FindAsync(taskId);
            if (task == null) return NotFound("Task not found.");

            task.Title = title;
            task.Description = description;
            await _context.SaveChangesAsync();

            return Ok("Task updated.");
        }

        [HttpDelete("delete-task/{taskId}")]
        public async Task<IActionResult> DeleteTask(int taskId)
        {
            var task = await _context.TaskItems.FindAsync(taskId);
            if (task == null) return NotFound("Task not found.");

            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();

            return Ok("Task deleted.");
        }

        [HttpGet("my-employees")]
        public async Task<IActionResult> GetMyEmployees()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized("User ID not found in token.");

            int userId = int.Parse(userIdClaim.Value);

            var managerId = await _context.Managers
                .Where(m => m.UserId == userId)
                .Select(m => m.Id)
                .FirstOrDefaultAsync();

            var employees = await _context.Employees
                .Where(e => e.ManagerId == managerId)
                .Include(e => e.User)
                .ToListAsync();

            var result = employees.Select(e => new { e.Id, Email = e.User.Email });
            return Ok(result);
        }
    }
}