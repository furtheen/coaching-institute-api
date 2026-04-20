using System.ComponentModel.DataAnnotations;

namespace CoachingInstitute.Api.DTOs;

public class EnrollmentDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    public int CourseId { get; set; }
}
