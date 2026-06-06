namespace OncoScanAI.API.DTOs
{
    public class PredictResponseDto
    {
        public bool has_tumor { get; set; }
        public double classification_confidence { get; set; }
        public List<DetectionDto> detections { get; set; }
        public string visualization { get; set; }
    }

    public class DetectionDto
    {
        public int @class { get; set; }
        public double confidence { get; set; }
    }
}