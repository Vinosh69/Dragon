using System.ComponentModel.DataAnnotations;
namespace Dragon.Models
{
    public class CourseStream
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Desc { get; set; }

        // Navigation Properties
        public ICollection<Student> Students { get; set; }
        public ICollection<Professor> Professors { get; set; }
    }
}
