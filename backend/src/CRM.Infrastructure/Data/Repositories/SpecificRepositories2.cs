using CRM.Domain.Entities;
using CRM.Domain.Interfaces.Repositories;
using CRM.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Data.Repositories;

public class ContactRepository : Repository<Contact>, IContactRepository
{
    public ContactRepository(CRMDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Contact>> GetByCustomerAsync(Guid customerId)
    {
        return await _dbSet
            .Where(c => c.CustomerId == customerId)
            .OrderByDescending(c => c.IsPrimaryContact)
            .ToListAsync();
    }

    public async Task<Contact?> GetPrimaryContactAsync(Guid customerId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(c => c.CustomerId == customerId && c.IsPrimaryContact);
    }

    public async Task<Contact?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.Email.Value == email.ToLower());
    }
}

public class ActivityRepository : Repository<Activity>, IActivityRepository
{
    public ActivityRepository(CRMDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Activity>> GetByUserAsync(Guid userId)
    {
        return await _dbSet
            .Include(a => a.Lead)
            .Include(a => a.Customer)
            .Include(a => a.Opportunity)
            .Include(a => a.Contact)
            .Where(a => a.AssignedToUserId == userId)
            .OrderBy(a => a.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Activity>> GetByLeadAsync(Guid leadId)
    {
        return await _dbSet
            .Where(a => a.LeadId == leadId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Activity>> GetByCustomerAsync(Guid customerId)
    {
        return await _dbSet
            .Where(a => a.CustomerId == customerId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Activity>> GetByOpportunityAsync(Guid opportunityId)
    {
        return await _dbSet
            .Where(a => a.OpportunityId == opportunityId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Activity>> GetUpcomingAsync(Guid userId)
    {
        var today = DateTime.UtcNow.Date;
        return await _dbSet
            .Where(a => a.AssignedToUserId == userId &&
                       a.DueDate != null &&
                       a.DueDate.Value.Date >= today &&
                       a.Status != Domain.Enums.ActivityStatus.Completed)
            .OrderBy(a => a.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Activity>> GetOverdueAsync(Guid userId)
    {
        var today = DateTime.UtcNow.Date;
        return await _dbSet
            .Where(a => a.AssignedToUserId == userId &&
                       a.DueDate != null &&
                       a.DueDate.Value.Date < today &&
                       a.Status != Domain.Enums.ActivityStatus.Completed)
            .ToListAsync();
    }
}

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(CRMDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<User>> GetActiveUsersAsync()
    {
        return await _dbSet.Where(u => u.IsActive).ToListAsync();
    }
}
