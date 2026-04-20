using CoachingInstitute.Api.DTOs;
using CoachingInstitute.Api.Models;

namespace CoachingInstitute.Api.Services.Interfaces;

public interface IEnrollmentService
{
    Task<(bool IsSuccess, string? Error, Enrollment? Enrollment)> CreateEnrollmentAsync(EnrollmentDto dto);
}
