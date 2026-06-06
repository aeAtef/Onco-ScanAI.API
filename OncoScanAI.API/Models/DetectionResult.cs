using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OncoScanAI.API.Models
{
    public class DetectionResult
    {
        [Key]
        public int ResultID { get; set; }

        public int ImageID { get; set; }

        public bool HasCancer { get; set; }

        public string? CancerType { get; set; }

        public double Confidence { get; set; }

        public string? AIResponse { get; set; }

        public DateTime DetectionDate { get; set; } = DateTime.Now;

        [ForeignKey(nameof(ImageID))]
        public XrayImage? XrayImage { get; set; }

        string? visualizationPath = null;
}
}