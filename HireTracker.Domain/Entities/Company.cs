using System.ComponentModel.DataAnnotations;
namespace HireTracker.Domain.Entities;
public class Company
{
    public int Id { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
}   