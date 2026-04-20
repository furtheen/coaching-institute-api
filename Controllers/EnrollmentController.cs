using CoachingInstitute.Api.DTOs;
using CoachingInstitute.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CoachingInstitute.Api.Controllers;

[ApiController]
[Route("api/enroll")]
public class EnrollmentController(IEnrollmentService enrollmentService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Enroll([FromBody] EnrollmentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var result = await enrollmentService.CreateEnrollmentAsync(dto);
        if (!result.IsSuccess)
        {
            if (result.Error == "Course not found.")
            {
                return NotFound(new { message = result.Error });
            }

            return BadRequest(new { message = result.Error });
        }

        return StatusCode(StatusCodes.Status201Created, new
        {
            message = "Enrollment created successfully.",
            enrollment = result.Enrollment
        });
    }
}
