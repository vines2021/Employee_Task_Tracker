using System.ComponentModel.DataAnnotations;

namespace EmployeeTaskTracker.API.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; } // "Manager" or "Employee"
    }
}