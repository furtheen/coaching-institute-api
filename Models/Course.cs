using System.ComponentModel.DataAnnotations;

namespace CoachingInstitute.Api.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 1_000_000)]
    public decimal Price { get; set; }

    [Required]
    [MaxLength(50)]
    public string Duration { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string Technologies { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int SeatsAvailable { get; set; }
}
