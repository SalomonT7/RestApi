using ApplicantsApi.Data;
using ApplicantsApi.Models;
using ApplicantsApi.Models.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApplicantsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicantsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ApplicantsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> CreateApplicant([FromBody] CreateApplicantRequest request)
        {
            var applicant = new Applicant
            {
                FirstName = request.First_Name,
                LastName = request.Last_Name,
                Email = request.Email,
                Age = request.Age,
                State = request.State
            };

            _db.Applicants.Add(applicant);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Applicant created successfully", id = applicant.Id });
        }

        [HttpPost("filter")]
        public async Task<IActionResult> FilterApplicants([FromBody] FilterApplicantsRequest request)
        {
            var query = _db.Applicants.AsQueryable();

            if (!string.IsNullOrEmpty(request.State))
                query = query.Where(a => a.State == request.State);

            if (request.Age.HasValue)
                query = query.Where(a => a.Age == request.Age.Value);

            return Ok(await query.ToListAsync());
        }

        [HttpPost("update-email")]
        public async Task<IActionResult> UpdateEmail([FromBody] UpdateEmailRequest request)
        {
            var applicant = await _db.Applicants.FindAsync(request.Id);
            if (applicant == null)
                return NotFound(new { message = $"No applicant found with ID {request.Id}" });

            applicant.Email = request.Email;
            await _db.SaveChangesAsync();

            return Ok(new { message = "Email updated successfully" });
        }

        [HttpPost("delete")]
        public async Task<IActionResult> DeleteApplicant([FromBody] DeleteApplicantRequest request)
        {
            var applicant = await _db.Applicants.FindAsync(request.Id);
            if (applicant == null)
                return NotFound(new { message = $"No applicant found with ID {request.Id}" });

            _db.Applicants.Remove(applicant);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Applicant deleted successfully" });
        }

        [HttpPost("by-state")]
        public async Task<IActionResult> ApplicantsByState([FromBody] ApplicantsByStateRequest request)
        {
            var applicants = await _db.Applicants
                .Where(a => a.State == request.State)
                .ToListAsync();

            return Ok(applicants);
        }
    }
}
