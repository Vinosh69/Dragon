using System.ComponentModel.DataAnnotations;
namespace Dragon.Models
{
    public class Admin
    {

        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
    }
}
