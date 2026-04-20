using CoachingInstitute.Api.Data;
using CoachingInstitute.Api.Models;
using CoachingInstitute.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CoachingInstitute.Api.Services;

public class CourseService(AppDbContext dbContext) : ICourseService
{
    public async Task<IReadOnlyList<Course>> GetAllCoursesAsync()
    {
        return await dbContext.Courses
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync();
    }

    public async Task<Course?> GetCourseByIdAsync(int id)
    {
        return await dbContext.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}
