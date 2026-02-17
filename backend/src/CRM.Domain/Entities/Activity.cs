using CRM.Domain.Enums;

namespace CRM.Domain.Entities;

public class Activity : BaseEntity
{
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ActivityType Type { get; set; }
    public ActivityStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public int Priority { get; set; } // 1-5
    public Guid AssignedToUserId { get; set; }
    
    // Relacionamentos polimórficos
    public Guid? LeadId { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? OpportunityId { get; set; }
    public Guid? ContactId { get; set; }
    
    // Navigation properties
    public User AssignedToUser { get; set; } = null!;
    public Lead? Lead { get; set; }
    public Customer? Customer { get; set; }
    public Opportunity? Opportunity { get; set; }
    public Contact? Contact { get; set; }
}
