using CoachingInstitute.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CoachingInstitute.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class CourseController(ICourseService courseService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllCourses()
    {
        var courses = await courseService.GetAllCoursesAsync();
        return Ok(courses);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCourseById(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Id must be a positive integer." });
        }

        var course = await courseService.GetCourseByIdAsync(id);
        if (course is null)
        {
            return NotFound(new { message = "Course not found." });
        }

        return Ok(course);
    }
}
