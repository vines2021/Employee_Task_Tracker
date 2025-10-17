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

        [ForeignKey("AssignedByUser")]
        public int AssignedByUserId { get; set; }

        public User AssignedByUser { get; set; }

        [ForeignKey("AssignedToUser")]
        public int AssignedToUserId { get; set; }
        public User AssignedToUser { get; set; }
    }
}
