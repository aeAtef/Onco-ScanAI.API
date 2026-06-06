using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OncoScanAI.API.Models
{
    public class XrayImage
    {
        [Key]
        public int ImageID { get; set; }

        public int PatientID { get; set; }

        public string ImagePath { get; set; } = string.Empty;

        public DateTime UploadDate { get; set; } = DateTime.Now;

        [ForeignKey(nameof(PatientID))]
        public Patient? Patient { get; set; }

        public ICollection<DetectionResult> DetectionResults { get; set; } = new List<DetectionResult>();
    }


}