using CoachingInstitute.Api.Data;
using CoachingInstitute.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CoachingInstitute.Api.Services;

public class PaymentService(AppDbContext dbContext) : IPaymentService
{
    public async Task<(bool IsSuccess, string? Error)> MarkPaymentAsPaidAsync(int enrollmentId)
    {
        var enrollment = await dbContext.Enrollments.FirstOrDefaultAsync(e => e.Id == enrollmentId);
        if (enrollment is null)
        {
            return (false, "Enrollment not found.");
        }

        if (enrollment.PaymentStatus == "Paid")
        {
            return (false, "Payment already marked as paid.");
        }

        enrollment.PaymentStatus = "Paid";
        await dbContext.SaveChangesAsync();

        return (true, null);
    }
}
