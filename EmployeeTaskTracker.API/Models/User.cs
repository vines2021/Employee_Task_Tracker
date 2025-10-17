using EmployeeTaskTracker.API.Models;


public class User
{
    public int Id { get; set; }

    public string Username { get; set; }

    public string Name { get; set; }

    public string Password { get; set; }

    public int? ManagerId { get; set; }

    public User? Manager { get; set; }

    public string Role { get; set; }

    public ICollection<User>? Employees { get; set; }

    public ICollection<TaskItem>? AssignedTasks { get; set; } 

    public ICollection<TaskItem>? CreatedTasks { get; set; }  
}