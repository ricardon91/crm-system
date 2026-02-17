namespace CRM.Application.DTOs;

public record CustomerDto(
    Guid Id,
    string Name,
    string? CompanyName,
    string Email,
    string? Phone,
    AddressDto? Address,
    string? Industry,
    decimal? AnnualRevenue,
    int? EmployeeCount,
    string? Website,
    string? Notes,
    string Status,
    DateTime? LastContactDate,
    DateTime CreatedAt
);

public record CustomerListDto(
    Guid Id,
    string Name,
    string? CompanyName,
    string Email,
    string Status,
    DateTime CreatedAt
);

public record CreateCustomerRequest(
    string Name,
    string? CompanyName,
    string Email,
    string? Phone,
    AddressDto? Address,
    string? Industry,
    decimal? AnnualRevenue,
    int? EmployeeCount,
    string? Website,
    string? Notes
);

public record UpdateCustomerRequest(
    string Name,
    string? CompanyName,
    string Email,
    string? Phone,
    AddressDto? Address,
    string? Industry,
    decimal? AnnualRevenue,
    int? EmployeeCount,
    string? Website,
    string? Notes,
    string Status
);

public record AddressDto(
    string Street,
    string City,
    string State,
    string PostalCode,
    string Country
);
