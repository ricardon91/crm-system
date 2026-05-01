using CRM.Application.DTOs;
using CRM.Application.Interfaces;
using CRM.Domain.Entities;
using CRM.Domain.Enums;
using CRM.Domain.Interfaces.Repositories;
using CRM.Domain.ValueObjects;

namespace CRM.Application.Services;

public class LeadService : ILeadService
{
    private readonly ILeadRepository _leadRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IUserRepository _userRepository;

    public LeadService(
        ILeadRepository leadRepository,
        ICustomerRepository customerRepository,
        IUserRepository userRepository)
    {
        _leadRepository = leadRepository;
        _customerRepository = customerRepository;
        _userRepository = userRepository;
    }

    public async Task<LeadDto> GetByIdAsync(Guid id)
    {
        var lead = await _leadRepository.GetByIdAsync(id);
        if (lead == null)
            throw new KeyNotFoundException($"Lead with ID {id} not found");

        return MapToDto(lead);
    }

    public async Task<IEnumerable<LeadListDto>> GetAllAsync()
    {
        var leads = await _leadRepository.GetAllAsync();
        return leads.Select(MapToListDto);
    }

    public async Task<IEnumerable<LeadListDto>> GetByStatusAsync(LeadStatus status)
    {
        var leads = await _leadRepository.GetByStatusAsync(status);
        return leads.Select(MapToListDto);
    }

    public async Task<IEnumerable<LeadListDto>> GetByAssignedUserAsync(Guid userId)
    {
        var leads = await _leadRepository.GetByAssignedUserAsync(userId);
        return leads.Select(MapToListDto);
    }

    public async Task<LeadDto> CreateAsync(CreateLeadRequest request)
    {
        var lead = new Lead
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = Email.Create(request.Email),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : Phone.Create(request.Phone),
            CompanyName = request.CompanyName,
            JobTitle = request.JobTitle,
            Source = request.Source,
            Status = LeadStatus.New,
            Score = 0,
            Notes = request.Notes,
            AssignedToUserId = request.AssignedToUserId
        };

        await _leadRepository.AddAsync(lead);
        return MapToDto(lead);
    }

    public async Task<LeadDto> UpdateAsync(Guid id, UpdateLeadRequest request)
    {
        var lead = await _leadRepository.GetByIdAsync(id);
        if (lead == null)
            throw new KeyNotFoundException($"Lead with ID {id} not found");

        lead.FirstName = request.FirstName;
        lead.LastName = request.LastName;
        lead.Email = Email.Create(request.Email);
        lead.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : Phone.Create(request.Phone);
        lead.CompanyName = request.CompanyName;
        lead.JobTitle = request.JobTitle;
        lead.Status = request.Status;
        lead.Score = request.Score;
        lead.Notes = request.Notes;
        lead.AssignedToUserId = request.AssignedToUserId;

        await _leadRepository.UpdateAsync(lead);
        return MapToDto(lead);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _leadRepository.DeleteAsync(id);
    }

    public async Task<LeadDto> ConvertToCustomerAsync(Guid leadId)
    {
        var lead = await _leadRepository.GetByIdAsync(leadId);
        if (lead == null)
            throw new KeyNotFoundException($"Lead with ID {leadId} not found");

        if (lead.Status == LeadStatus.Converted)
            throw new InvalidOperationException("Lead already converted");

        var customer = new Customer
        {
            Name = lead.FullName,
            CompanyName = lead.CompanyName,
            Email = lead.Email,
            Phone = lead.Phone,
            Status = CustomerStatus.Active,
            Notes = lead.Notes
        };

        await _customerRepository.AddAsync(customer);

        lead.Status = LeadStatus.Converted;
        lead.ConvertedDate = DateTime.UtcNow;
        lead.ConvertedToCustomerId = customer.Id;
        await _leadRepository.UpdateAsync(lead);

        return MapToDto(lead);
    }

    private static LeadDto MapToDto(Lead lead)
    {
        return new LeadDto(
            lead.Id,
            lead.FirstName,
            lead.LastName,
            lead.FullName,
            lead.Email.Value,
            lead.Phone?.Value,
            lead.CompanyName,
            lead.JobTitle,
            lead.Status,
            lead.Source,
            lead.Score,
            lead.Notes,
            lead.AssignedToUserId,
            lead.AssignedToUser?.FullName,
            lead.CreatedAt,
            lead.UpdatedAt
        );
    }

    private static LeadListDto MapToListDto(Lead lead)
    {
        return new LeadListDto(
            lead.Id,
            lead.FullName,
            lead.Email.Value,
            lead.CompanyName,
            lead.Status,
            lead.Score,
            lead.CreatedAt
        );
    }
}
