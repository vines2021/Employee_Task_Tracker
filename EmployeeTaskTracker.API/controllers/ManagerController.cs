using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeTaskTracker.API.Data;
using EmployeeTaskTracker.API.Models;
using Microsoft.AspNetCore.Authorization;

namespace EmployeeTaskTracker.API.Controllers
{
    [Authorize(Policy = "ManagerPolicy")]
    [ApiController]
    [Route("api/[controller]")]
    public class ManagerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ManagerController(AppDbContext context)
        {
            _context = context;
        }

        // Assign a task to an employee
        [HttpPost("assign-task")]
        public async Task<IActionResult> AssignTask(string title, string description, int managerId, int employeeId)
        {
            var task = new TaskItem
            {
                Title = title,
                Description = description,
                Progress = "Not Started",
                AssignedByUserId = managerId,
                AssignedToUserId = employeeId
            };

            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();

            return Ok("Task assigned successfully.");
        }

        // Update task details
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

        // Delete a task
        [HttpDelete("delete-task/{taskId}")]
        public async Task<IActionResult> DeleteTask(int taskId)
        {
            var task = await _context.TaskItems.FindAsync(taskId);
            if (task == null) return NotFound("Task not found.");

            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();

            return Ok("Task deleted.");
        }

        // Get employees under a manager
        [HttpGet("my-employees/{managerId}")]
        public async Task<IActionResult> GetMyEmployees(int managerId)
        {
            var employees = await _context.Users
                .Where(u => u.ManagerId == managerId)
                .ToListAsync();

            var result = employees.Select(e => new
            {
                e.Id,
                e.Username,
                e.Name
            });

            return Ok(result);
        }
    }
}
