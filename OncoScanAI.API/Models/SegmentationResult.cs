using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OncoScanAI.API.Models
{
    public class SegmentationResult
    {
        [Key]
        public int SegmentationID { get; set; }

        [Required]
        public int ImageID { get; set; }

        [Required]
        public string SegmentedImagePath { get; set; }

        public DateTime SegmentationDate { get; set; } = DateTime.Now;

        // Navigation Property

        [ForeignKey("ImageID")]
        public XrayImage XrayImage { get; set; }
    }
}