using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeTaskTracker.API.Models
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        public string Progress { get; set; }

        [ForeignKey("Manager")]
        public int AssignedByManagerId { get; set; }
        public Manager AssignedByManager { get; set; }

        [ForeignKey("Employee")]
        public int AssignedToEmployeeId { get; set; }
        public Employee AssignedToEmployee { get; set; }
    }
}