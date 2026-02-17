using CRM.Application.DTOs;
using CRM.Domain.Enums;

namespace CRM.Application.Interfaces;

public interface ILeadService
{
    Task<LeadDto> GetByIdAsync(Guid id);
    Task<IEnumerable<LeadListDto>> GetAllAsync();
    Task<IEnumerable<LeadListDto>> GetByStatusAsync(LeadStatus status);
    Task<IEnumerable<LeadListDto>> GetByAssignedUserAsync(Guid userId);
    Task<LeadDto> CreateAsync(CreateLeadRequest request);
    Task<LeadDto> UpdateAsync(Guid id, UpdateLeadRequest request);
    Task DeleteAsync(Guid id);
    Task<LeadDto> ConvertToCustomerAsync(Guid leadId);
}
