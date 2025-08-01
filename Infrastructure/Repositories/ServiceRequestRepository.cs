using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;

public class ServiceRequestRepository : Repository<ServiceRequest>, IServiceRequestRepository
{
    public ServiceRequestRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<ServiceRequest>> GetRequestsByUserIdAsync(long userId)
    {
        return await _dbSet
            .Where(r => r.CustomerRequesterId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }
}