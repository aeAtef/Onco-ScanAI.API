using System.Text;
using System.Text.Json;
using OncoScanAI.API.DTOs;
using System.Net.Http.Headers;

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

            return result;
        }
    }
}