namespace CRM.Domain.Enums;

public enum LeadStatus
{
    New = 1,
    Contacted = 2,
    Qualified = 3,
    Unqualified = 4,
    Converted = 5,
    Lost = 6
}

public enum LeadSource
{
    Website = 1,
    Referral = 2,
    SocialMedia = 3,
    Email = 4,
    PhoneCall = 5,
    TradeShow = 6,
    Advertisement = 7,
    Other = 8
}

public enum OpportunityStage
{
    Prospecting = 1,
    Qualification = 2,
    NeedsAnalysis = 3,
    Proposal = 4,
    Negotiation = 5,
    Closed = 6
}

public enum OpportunityStatus
{
    Open = 1,
    Won = 2,
    Lost = 3,
    Abandoned = 4
}

public enum ActivityType
{
    Call = 1,
    Email = 2,
    Meeting = 3,
    Task = 4,
    Deadline = 5,
    Note = 6
}

public enum ActivityStatus
{
    Planned = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4,
    Overdue = 5
}
