using System.ComponentModel.DataAnnotations;

namespace MyPortfolio.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string? Name { get; set; }

        [Required, EmailAddress, StringLength(200)]
        public string? Email { get; set; }

        [StringLength(120)]
        public string? Subject { get; set; }

        [Required, StringLength(2000)]
        public string? Message { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}
