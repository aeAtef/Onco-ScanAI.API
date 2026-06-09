namespace OncoScanAI.API.DTOs
{
    public class PredictResponseDto
    {
        public bool has_tumor { get; set; }
        public double classification_confidence { get; set; }
        public List<DetectionDto>? detections { get; set; }
        public string? visualization { get; set; }
        public string? Report { get; set; }
    }

    public class DetectionDto
    {
        public int @class { get; set; }
        public double confidence { get; set; }
    }

    public class MedicalReportDto
    {
        public string? findings { get; set; }
        public string?  impression { get; set; }
        public string?  assessment { get; set; }
        public string? recommendations { get; set; }
    }
}