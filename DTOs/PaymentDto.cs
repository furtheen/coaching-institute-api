using System.ComponentModel.DataAnnotations;

namespace CoachingInstitute.Api.DTOs;

public class PaymentDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int EnrollmentId { get; set; }
}
