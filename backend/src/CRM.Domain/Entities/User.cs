using Microsoft.AspNetCore.Identity;

namespace CRM.Domain.Entities;

public class User : IdentityUser<Guid>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string? ProfileImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    
    // Navigation properties
    public ICollection<Lead> AssignedLeads { get; set; } = new List<Lead>();
    public ICollection<Opportunity> AssignedOpportunities { get; set; } = new List<Opportunity>();
    public ICollection<Activity> AssignedActivities { get; set; } = new List<Activity>();
}
