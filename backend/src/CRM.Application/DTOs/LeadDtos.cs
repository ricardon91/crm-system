using CRM.Domain.Enums;

namespace CRM.Application.DTOs;

public record LeadDto(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string? Phone,
    string? CompanyName,
    string? JobTitle,
    LeadStatus Status,
    LeadSource Source,
    int Score,
    string? Notes,
    Guid? AssignedToUserId,
    string? AssignedToUserName,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record CreateLeadRequest(
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? CompanyName,
    string? JobTitle,
    LeadSource Source,
    string? Notes,
    Guid? AssignedToUserId
);

public record UpdateLeadRequest(
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    string? CompanyName,
    string? JobTitle,
    LeadStatus Status,
    int Score,
    string? Notes,
    Guid? AssignedToUserId
);

public record LeadListDto(
    Guid Id,
    string FullName,
    string Email,
    string? CompanyName,
    LeadStatus Status,
    int Score,
    DateTime CreatedAt
);
