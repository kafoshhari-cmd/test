using System.ComponentModel.DataAnnotations;

namespace ToDoList.Models
{
    public class User
    {
public int UserId { get; set; }
        [Required]    
        public  string Name { get; set; }
        [Required]
        public string Email { get; set; }

        [Required]
        public string password { get; set; }
        public List<TaskItem>? Tasks { get; set; }
        public String Role { get; set; } = "User";
    }
}
