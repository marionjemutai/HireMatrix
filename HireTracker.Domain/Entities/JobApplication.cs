using System.ComponentModel.DataAnnotations;

namespace HireTracker.Domain.Entities;

public class JobApplication
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Position { get; set; } = string.Empty;

    [Required]
    public int CompanyId { get; set; }

    public Company? Company { get; set; }

    [Required]
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;

    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
}
