using CoachingInstitute.Api.Models;

namespace CoachingInstitute.Api.Services.Interfaces;

public interface ICourseService
{
    Task<IReadOnlyList<Course>> GetAllCoursesAsync();
    Task<Course?> GetCourseByIdAsync(int id);
}
