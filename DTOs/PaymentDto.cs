using System.ComponentModel.DataAnnotations;

namespace CoachingInstitute.Api.DTOs;

public class CreateOrderDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int EnrollmentId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Amount { get; set; }
}

public class VerifyPaymentDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int EnrollmentId { get; set; }

    [Required]
    public string RazorpayPaymentId { get; set; } = string.Empty;

    [Required]
    public string RazorpayOrderId { get; set; } = string.Empty;

    [Required]
    public string RazorpaySignature { get; set; } = string.Empty;
}
