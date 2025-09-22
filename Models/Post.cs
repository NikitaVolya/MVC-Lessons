using System.ComponentModel.DataAnnotations;

namespace MVC_Lesson.Models
{
    public class Post
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string Title { get; set; }
        [Required]
        [MaxLength(5000)]
        public string Content { get; set; }
        [Required]
        [MaxLength(50)]
        public string Author { get; set; }
    }
}
