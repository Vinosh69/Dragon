using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dragon.Models
{
    public class Student
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int CourseStreamId { get; set; }

        public int ParentId { get; set; }

        // Navigation properties
        public CourseStream? CourseStream { get; set; }

        public Parent? Parent { get; set; }
    }
}