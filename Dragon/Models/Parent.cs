using System.ComponentModel.DataAnnotations;
namespace Dragon.Models
{
    public class Parent
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public ICollection<Student> Students { get; set; }
    }
}
