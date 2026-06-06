using System.ComponentModel.DataAnnotations;

namespace OncoScanAI.API.Models
{
    public class Patient
    {
        [Key]
        public int PatientID { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public DateTime? BirthDate { get; set; }

        public string? Gender { get; set; }

        public string AccountType { get; set; } = "Normal";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties

        public ICollection<XrayImage> XrayImages { get; set; } = new List<XrayImage>();

        public ICollection<Report>? Reports { get; set; }

        public ICollection<ChatMessage>? ChatMessages { get; set; }
    }
}