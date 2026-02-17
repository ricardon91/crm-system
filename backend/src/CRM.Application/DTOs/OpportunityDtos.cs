using CRM.Domain.Enums;

namespace CRM.Application.DTOs;

public record OpportunityDto(
    Guid Id,
    string Name,
    Guid CustomerId,
    string CustomerName,
    decimal Amount,
    OpportunityStage Stage,
    int Probability,
    DateTime ExpectedCloseDate,
    DateTime? ActualCloseDate,
    string? Description,
    Guid? AssignedToUserId,
    string? AssignedToUserName,
    OpportunityStatus Status,
    string? LossReason,
    DateTime CreatedAt
);

public record OpportunityListDto(
    Guid Id,
    string Name,
    string CustomerName,
    decimal Amount,
    OpportunityStage Stage,
    int Probability,
    DateTime ExpectedCloseDate,
    OpportunityStatus Status
);

public record CreateOpportunityRequest(
    string Name,
    Guid CustomerId,
    decimal Amount,
    OpportunityStage Stage,
    int Probability,
    DateTime ExpectedCloseDate,
    string? Description,
    Guid? AssignedToUserId
);

public record UpdateOpportunityRequest(
    string Name,
    decimal Amount,
    OpportunityStage Stage,
    int Probability,
    DateTime ExpectedCloseDate,
    string? Description,
    Guid? AssignedToUserId,
    OpportunityStatus Status,
    string? LossReason
);
