using CRM.Domain.ValueObjects;

namespace CRM.Domain.Entities;

public class Customer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public Email Email { get; set; } = null!;
    public Phone? Phone { get; set; }
    public Address? Address { get; set; }
    public string? Industry { get; set; }
    public decimal? AnnualRevenue { get; set; }
    public int? EmployeeCount { get; set; }
    public string? Website { get; set; }
    public string? Notes { get; set; }
    public CustomerStatus Status { get; set; }
    public DateTime? LastContactDate { get; set; }
    
    // Navigation properties
    public ICollection<Contact> Contacts { get; set; } = new List<Contact>();
    public ICollection<Opportunity> Opportunities { get; set; } = new List<Opportunity>();
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}

public enum CustomerStatus
{
    Active = 1,
    Inactive = 2,
    Prospect = 3,
    Former = 4
}
