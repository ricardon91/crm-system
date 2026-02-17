using CRM.Domain.Entities;
using CRM.Domain.Enums;

namespace CRM.Domain.Interfaces.Repositories;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<IEnumerable<Customer>> GetByStatusAsync(CustomerStatus status);
    Task<Customer?> GetByEmailAsync(string email);
    Task<IEnumerable<Customer>> SearchAsync(string searchTerm);
}

public interface ILeadRepository : IRepository<Lead>
{
    Task<IEnumerable<Lead>> GetByStatusAsync(LeadStatus status);
    Task<IEnumerable<Lead>> GetByAssignedUserAsync(Guid userId);
    Task<Lead?> GetByEmailAsync(string email);
    Task<IEnumerable<Lead>> GetRecentLeadsAsync(int count);
}

public interface IOpportunityRepository : IRepository<Opportunity>
{
    Task<IEnumerable<Opportunity>> GetByCustomerAsync(Guid customerId);
    Task<IEnumerable<Opportunity>> GetByStageAsync(OpportunityStage stage);
    Task<IEnumerable<Opportunity>> GetByAssignedUserAsync(Guid userId);
    Task<decimal> GetTotalValueByStageAsync(OpportunityStage stage);
}

public interface IContactRepository : IRepository<Contact>
{
    Task<IEnumerable<Contact>> GetByCustomerAsync(Guid customerId);
    Task<Contact?> GetPrimaryContactAsync(Guid customerId);
    Task<Contact?> GetByEmailAsync(string email);
}

public interface IActivityRepository : IRepository<Activity>
{
    Task<IEnumerable<Activity>> GetByUserAsync(Guid userId);
    Task<IEnumerable<Activity>> GetByLeadAsync(Guid leadId);
    Task<IEnumerable<Activity>> GetByCustomerAsync(Guid customerId);
    Task<IEnumerable<Activity>> GetByOpportunityAsync(Guid opportunityId);
    Task<IEnumerable<Activity>> GetUpcomingAsync(Guid userId);
    Task<IEnumerable<Activity>> GetOverdueAsync(Guid userId);
}

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetActiveUsersAsync();
}
