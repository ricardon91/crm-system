using CRM.Domain.ValueObjects;

namespace CRM.Domain.Entities;

public class Contact : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public Email Email { get; set; } = null!;
    public Phone? Phone { get; set; }
    public Phone? MobilePhone { get; set; }
    public string? JobTitle { get; set; }
    public string? Department { get; set; }
    public bool IsPrimaryContact { get; set; }
    public Guid CustomerId { get; set; }
    
    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}
