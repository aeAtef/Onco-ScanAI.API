using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OncoScanAI.API.Data;
using OncoScanAI.API.DTOs;
using OncoScanAI.API.Models;
using OncoScanAI.API.Services;
using System.Security.Claims;
using System.Text.Json;

namespace OncoScanAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AIController : ControllerBase
    {
        private readonly AIService _aiService;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AIController(AIService aiService, ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _aiService = aiService;
            _context = context;
            _environment = environment;
        }

        public static void SaveBase64Image(string base64, string outputPath)
        {
            int commaIndex = base64.IndexOf(',');
            if (commaIndex >= 0)
                base64 = base64.Substring(commaIndex + 1);

            byte[] imageBytes = Convert.FromBase64String(base64);

            string? directory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            System.IO.File.WriteAllBytes(outputPath, imageBytes);
        }

        [HttpPost("xray")]
        public async Task<IActionResult> Predict(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No image uploaded");

            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int patientId))
                return Unauthorized();

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);


            var image = new XrayImage
            {
                PatientID = patientId,
                ImagePath = "/uploads/" + uniqueFileName
            };

            var result = await _aiService.PredictAsync(file);

            if (result == null)
                return StatusCode(500, "AI Service Error");
            
            SaveBase64Image(result.visualization ?? "", filePath);
            result.visualization = "";

            image.DetectionResults.Add(new DetectionResult
            {
                HasCancer = result.has_tumor,
                CancerType = result.has_tumor ? "Tumor" : "Normal",
                Confidence = result.classification_confidence,
                AIResponse = JsonSerializer.Serialize(result),
                DetectionDate = DateTime.Now
            });

            _context.XrayImages.Add(image);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                image = image.ImagePath,
                result
            });
        }

        [HttpPost("chat")]
        public async Task<IActionResult> SendMessage([FromBody] ChatRequestDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("Message is required");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
                return Unauthorized();

            var aiResponse = await _aiService.ChatAsync(request.Message);
            if (aiResponse == null)
                return StatusCode(500, "AI Error");

            var chat = new ChatMessage
            {
                PatientID = int.Parse(userId),
                Sender = "user",
                Message = request.Message,
                SentAt = DateTime.Now
            };

            var botReply = new ChatMessage
            {
                PatientID = int.Parse(userId),
                Sender = "ai",
                Message = aiResponse.Response ?? "",
                SentAt = DateTime.Now
            };

            _context.ChatMessages.Add(chat);
            _context.ChatMessages.Add(botReply);

            await _context.SaveChangesAsync();

            return Ok(aiResponse);
        }

        [HttpGet("chat/history")]
        public IActionResult GetHistory()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int userId))
                return Unauthorized();

            var history = _context.ChatMessages
                .Where(x => x.PatientID == userId)
                .OrderBy(x => x.SentAt)
                .ToList();

            if (history.Count == 0)
                return Ok("There is no history for this user.");

            return Ok(history);
        }


        [HttpGet("xray/history")]
        public async Task<IActionResult> GetXRayHistory()
        {
            if (!int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int patientId))
                return Unauthorized();

            var history = await _context.XrayImages
                .Where(x => x.PatientID == patientId)
                .OrderByDescending(x => x.UploadDate)
                .Select(x => new
                {
                    imageId = x.ImageID,
                    imagePath = x.ImagePath,
                    uploadDate = x.UploadDate,
                    detectionResults = x.DetectionResults
                        .OrderByDescending(d => d.DetectionDate)
                        .Select(d => new
                        {
                            resultId = d.ResultID,
                            hasCancer = d.HasCancer,
                            cancerType = d.CancerType,
                            confidence = d.Confidence,
                            aiResponse = d.AIResponse,
                            detectionDate = d.DetectionDate
                        })
                        .ToList()
                })
                .ToListAsync();

            if (history.Count == 0)
                return Ok("There is no xray history for this user.");

            return Ok(history);
        }
    }
}