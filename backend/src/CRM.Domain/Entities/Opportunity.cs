using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class Opportunity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public decimal Amount { get; set; }
    public OpportunityStage Stage { get; set; }
    public int Probability { get; set; } // 0-100
    public DateTime ExpectedCloseDate { get; set; }
    public DateTime? ActualCloseDate { get; set; }
    public string? Description { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public OpportunityStatus Status { get; set; }
    public string? LossReason { get; set; }
    
    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public User? AssignedToUser { get; set; }
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}
