using CRM.Domain.Entities;
using CRM.Domain.Enums;
using CRM.Domain.Interfaces.Repositories;
using CRM.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Data.Repositories;

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(CRMDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Customer>> GetByStatusAsync(CustomerStatus status)
    {
        return await _dbSet.Where(c => c.Status == status).ToListAsync();
    }

    public async Task<Customer?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.Email.Value == email.ToLower());
    }

    public async Task<IEnumerable<Customer>> SearchAsync(string searchTerm)
    {
        var term = searchTerm.ToLower();
        return await _dbSet
            .Where(c => c.Name.ToLower().Contains(term) ||
                       (c.CompanyName != null && c.CompanyName.ToLower().Contains(term)) ||
                       c.Email.Value.Contains(term))
            .ToListAsync();
    }
}

public class LeadRepository : Repository<Lead>, ILeadRepository
{
    public LeadRepository(CRMDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Lead>> GetByStatusAsync(LeadStatus status)
    {
        return await _dbSet
            .Include(l => l.AssignedToUser)
            .Where(l => l.Status == status)
            .ToListAsync();
    }

    public async Task<IEnumerable<Lead>> GetByAssignedUserAsync(Guid userId)
    {
        return await _dbSet
            .Where(l => l.AssignedToUserId == userId)
            .ToListAsync();
    }

    public async Task<Lead?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(l => l.Email.Value == email.ToLower());
    }

    public async Task<IEnumerable<Lead>> GetRecentLeadsAsync(int count)
    {
        return await _dbSet
            .OrderByDescending(l => l.CreatedAt)
            .Take(count)
            .ToListAsync();
    }
}

public class OpportunityRepository : Repository<Opportunity>, IOpportunityRepository
{
    public OpportunityRepository(CRMDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Opportunity>> GetByCustomerAsync(Guid customerId)
    {
        return await _dbSet
            .Include(o => o.Customer)
            .Include(o => o.AssignedToUser)
            .Where(o => o.CustomerId == customerId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Opportunity>> GetByStageAsync(OpportunityStage stage)
    {
        return await _dbSet
            .Include(o => o.Customer)
            .Where(o => o.Stage == stage)
            .ToListAsync();
    }

    public async Task<IEnumerable<Opportunity>> GetByAssignedUserAsync(Guid userId)
    {
        return await _dbSet
            .Include(o => o.Customer)
            .Where(o => o.AssignedToUserId == userId)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalValueByStageAsync(OpportunityStage stage)
    {
        return await _dbSet
            .Where(o => o.Stage == stage)
            .SumAsync(o => o.Amount);
    }
}
