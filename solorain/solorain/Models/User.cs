using System.ComponentModel.DataAnnotations;

namespace SolaRain.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string AdSoyad { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string SifreHash { get; set; }
    }
}
