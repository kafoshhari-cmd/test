using System.ComponentModel.DataAnnotations;

namespace ToDoList.Models
{
    public class TaskItem
    {
        public int TaskItemId { get; set; }
        [Required]
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = "Pending";
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
