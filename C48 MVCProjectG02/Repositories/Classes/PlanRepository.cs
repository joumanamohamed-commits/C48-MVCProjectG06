using C48_MVCProjectG02.Contexts;
using C48_MVCProjectG02.Entities;
using C48_MVCProjectG02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace C48_MVCProjectG02.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? predicate = null,CancellationToken ct = default)
        {
            var query = _dbContext.Plans.AsNoTracking();
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            return await query.ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
