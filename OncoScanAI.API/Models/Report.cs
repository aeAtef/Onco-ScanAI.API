using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OncoScanAI.API.Models
{
    public class Report
    {
        [Key]
        public int ReportID { get; set; }

        public int PatientID { get; set; }

        public int ImageID { get; set; }

        public string? ReportText { get; set; }

        public DateTime GeneratedAt { get; set; } = DateTime.Now;

        // Navigation Properties

        [ForeignKey("PatientID")]
        public Patient Patient { get; set; }

        [ForeignKey("ImageID")]
        public XrayImage XrayImage { get; set; }
    }
}