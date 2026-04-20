using CoachingInstitute.Api.DTOs;
using CoachingInstitute.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CoachingInstitute.Api.Controllers;

[ApiController]
[Route("api/payment")]
public class PaymentController(IPaymentService paymentService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> MarkPaid([FromBody] PaymentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var result = await paymentService.MarkPaymentAsPaidAsync(dto.EnrollmentId);
        if (!result.IsSuccess)
        {
            if (result.Error == "Payment already marked as paid.")
            {
                return Conflict(new { message = result.Error });
            }

            return NotFound(new { message = result.Error });
        }

        return Ok(new { message = "Payment marked as paid successfully." });
    }
}
