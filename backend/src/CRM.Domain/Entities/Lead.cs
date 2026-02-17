using CRM.Domain.ValueObjects;
using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class Lead : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public Email Email { get; set; } = null!;
    public Phone? Phone { get; set; }
    public string? CompanyName { get; set; }
    public string? JobTitle { get; set; }
    public LeadStatus Status { get; set; }
    public LeadSource Source { get; set; }
    public int Score { get; set; }
    public string? Notes { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public DateTime? ConvertedDate { get; set; }
    public Guid? ConvertedToCustomerId { get; set; }
    
    // Navigation properties
    public User? AssignedToUser { get; set; }
    public Customer? ConvertedToCustomer { get; set; }
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}
