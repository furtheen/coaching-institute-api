using CoachingInstitute.Api.Data;
using CoachingInstitute.Api.DTOs;
using CoachingInstitute.Api.Models;
using CoachingInstitute.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CoachingInstitute.Api.Services;

public class EnrollmentService(AppDbContext dbContext) : IEnrollmentService
{
    public async Task<(bool IsSuccess, string? Error, Enrollment? Enrollment)> CreateEnrollmentAsync(EnrollmentDto dto)
    {
        var course = await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == dto.CourseId);
        if (course is null)
        {
            return (false, "Course not found.", null);
        }

        if (course.SeatsAvailable <= 0)
        {
            return (false, "No seats available for this course.", null);
        }

        var enrollment = new Enrollment
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim(),
            CourseId = dto.CourseId,
            PaymentStatus = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        course.SeatsAvailable -= 1;

        await dbContext.Enrollments.AddAsync(enrollment);
        await dbContext.SaveChangesAsync();

        return (true, null, enrollment);
    }
}
