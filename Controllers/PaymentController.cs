using CoachingInstitute.Api.DTOs;
using CoachingInstitute.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;

namespace CoachingInstitute.Api.Controllers;

[ApiController]
[Route("api/payment")]
public class PaymentController(IPaymentService paymentService, IConfiguration configuration) : ControllerBase
{
    [HttpPost("create-order")]
    public IActionResult CreateOrder([FromBody] CreateOrderDto dto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var keyId = configuration["Razorpay:KeyId"];
        var keySecret = configuration["Razorpay:KeySecret"];
        if (string.IsNullOrWhiteSpace(keyId) || string.IsNullOrWhiteSpace(keySecret))
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = "Razorpay keys are not configured."
            });
        }

        var client = new RazorpayClient(keyId, keySecret);
        var enrollmentId = dto.EnrollmentId ?? 0;

        var options = new Dictionary<string, object>
        {
            { "amount", dto.Amount * 100 }, // Razorpay expects amount in paisa
            { "currency", "INR" },
            { "receipt", $"enr_{enrollmentId}_{Guid.NewGuid():N}" },
            { "notes", new Dictionary<string, string> { { "enrollmentId", enrollmentId.ToString() } } }
        };

        var order = client.Order.Create(options);
        return Ok(order.Attributes);
    }

    [HttpPost("verify")]
    public async Task<IActionResult> Verify([FromBody] VerifyPaymentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var keySecret = configuration["Razorpay:KeySecret"];
        if (string.IsNullOrWhiteSpace(keySecret))
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = "Razorpay key secret is not configured."
            });
        }

        try
        {
            var attributes = new Dictionary<string, string>
            {
                { "razorpay_payment_id", dto.RazorpayPaymentId },
                { "razorpay_order_id", dto.RazorpayOrderId },
                { "razorpay_signature", dto.RazorpaySignature }
            };

            Utils.verifyPaymentSignature(attributes);
        }
        catch (Exception)
        {
            return BadRequest(new { message = "Payment signature verification failed." });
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

        return Ok(new { status = "Payment verified and marked as paid." });
    }
}
