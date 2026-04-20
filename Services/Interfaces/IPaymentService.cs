namespace CoachingInstitute.Api.Services.Interfaces;

public interface IPaymentService
{
    Task<(bool IsSuccess, string? Error)> MarkPaymentAsPaidAsync(int enrollmentId);
}
