using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OncoScanAI.API.Models
{
    public class ChatMessage
    {
        [Key]
        public int MessageID { get; set; }

        [Required]
        public int PatientID { get; set; }

        [Required]
        public string Sender { get; set; }

        [Required]
        public string Message { get; set; }

        public string? AIResponse { get; set; }

        public DateTime SentAt { get; set; } = DateTime.Now;

        [ForeignKey("PatientID")]
        public Patient Patient { get; set; }
    }
}