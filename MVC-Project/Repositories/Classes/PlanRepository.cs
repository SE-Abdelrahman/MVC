using Microsoft.EntityFrameworkCore;
using MVC_Project.Contexts;
using MVC_Project.Entities.DetailsEntities;
using MVC_Project.Repositories.Interfaces;

namespace MVC_Project.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly AppDbContext _dbContext;

        public PlanRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"{ex}");
                return 0;
            }
        }
    }
}
