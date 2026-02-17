using System.ComponentModel.DataAnnotations;
namespace Dragon.Models
{
    public class Professor
    {
       
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public int CourseStreamId { get; set; }
        public CourseStream CourseStream { get; set; } = null!;
    }
}
