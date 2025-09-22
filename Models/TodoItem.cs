using System.ComponentModel.DataAnnotations;

namespace MVC_Lesson.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        [Required]
        [StringLength(80)]
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
    }
}
