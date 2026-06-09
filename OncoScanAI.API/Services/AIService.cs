using OncoScanAI.API.DTOs;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace OncoScanAI.API.Services
{
    public class AIService
    {
        private readonly HttpClient _httpClient;

        public AIService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        private class HuggingFaceChatResponseDto
        {
            public string? Answer { get; set; }
        }

        public async Task<ChatResponseDto?> ChatAsync(string message)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(new { message }),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync(
                "https://mgdan-bone-metastasis-api.hf.space/chat",
                content
            );

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            var hfResponse = JsonSerializer.Deserialize<HuggingFaceChatResponseDto>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );

            return new ChatResponseDto
            {
                Response = hfResponse?.Answer
            };
        }
        public static string HtmlToPlainText(string? html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return string.Empty;

            string text = Regex.Replace(html, "<[^>]+>", " ");
            text = WebUtility.HtmlDecode(text);
            text = Regex.Replace(text, @"\s+", " ").Trim();

            return text;
        }
        public class GenerateReportRequest
        {
            public bool HasTumor { get; set; }
            public double ClassificationConfidence { get; set; }
            public object Detections { get; set; } = default!;
        }

        public class GenerateReportResponse
        {
            public string Report { get; set; } = string.Empty;
            public string ChatSessionId { get; set; } = string.Empty;
        }
        public async Task<GenerateReportResponse?> GenerateReportAsync(bool hasTumor, double classificationConfidence, object detections)
        {
            var request = new GenerateReportRequest
            {
                HasTumor = hasTumor,
                ClassificationConfidence = classificationConfidence,
                Detections = detections
            };

            var content = new StringContent(
                JsonSerializer.Serialize(request, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
                }),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync(
                "https://mgdan-bone-metastasis-api.hf.space/generate-report",
                content
            );

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<GenerateReportResponse>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }
        public async Task<PredictResponseDto?> PredictAsync(IFormFile file)
        {
            using var content = new MultipartFormDataContent();

            using var stream = file.OpenReadStream();
            var fileContent = new StreamContent(stream);

            fileContent.Headers.ContentType =
                new MediaTypeHeaderValue(file.ContentType);

            content.Add(fileContent, "file", file.FileName);

            var response = await _httpClient.PostAsync(
                "https://mgdan-bone-metastasis-api.hf.space/predict",
                content
            );

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<PredictResponseDto>(
                json,
                options: new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );

            if (result == null)
                return null;

            var reportResponse = await GenerateReportAsync(
                result.has_tumor,
                result.classification_confidence,
                result.detections ?? []
            );

            if (reportResponse != null)
                result.Report = HtmlToPlainText(reportResponse.Report);
            Console.WriteLine(result);
            return result;
        }
    }
}