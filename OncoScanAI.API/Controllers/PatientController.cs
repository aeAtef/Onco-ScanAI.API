using OncoScanAI.API.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace OncoScanAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PatientController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("dashboard/{patientId}")]
        public async Task<IActionResult> GetDashboard(int patientId)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.PatientID == patientId);

            if (patient == null)
                return NotFound();

            var images = await _context.XrayImages
                .Where(x => x.PatientID == patientId)
                .ToListAsync();

            var result = new List<object>();

            foreach (var img in images)
            {
                var detection = await _context.DetectionResults
                    .Where(d => d.ImageID == img.ImageID)
                    .OrderByDescending(d => d.DetectionDate)
                    .FirstOrDefaultAsync();

                result.Add(new
                {
                    imageId = img.ImageID,
                    imagePath = img.ImagePath,
                    uploadDate = img.UploadDate,
                    detection = detection == null ? null : new
                    {
                        hasCancer = detection.HasCancer,
                        confidence = detection.Confidence,
                        type = detection.CancerType
                    }
                });
            }

            return Ok(new
            {
                patientId = patient.PatientID,
                name = patient.FirstName + " " + patient.LastName,
                images = result
            });
        }


        [Authorize]
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory()
        {
            var patientIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (patientIdClaim == null)
                return Unauthorized();

            int patientId = int.Parse(patientIdClaim);

            var history = await _context.XrayImages
                .Where(x => x.PatientID == patientId)
                .Select(x => new
                {
                    imageId = x.ImageID,
                    imagePath = x.ImagePath,
                    uploadDate = x.UploadDate,

                    detection = _context.DetectionResults
                        .Where(d => d.ImageID == x.ImageID)
                        .OrderByDescending(d => d.DetectionDate)
                        .Select(d => new
                        {
                            hasCancer = d.HasCancer,
                            cancerType = d.CancerType,
                            confidence = Math.Round(d.Confidence * 100, 2),
                            detectionDate = d.DetectionDate
                        })
                        .FirstOrDefault()
                })
                .OrderByDescending(x => x.uploadDate)
                .ToListAsync();

            return Ok(history);
        }
    }
}