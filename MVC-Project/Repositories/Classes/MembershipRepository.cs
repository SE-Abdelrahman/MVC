using Microsoft.EntityFrameworkCore;
using MVC_Project.Contexts;
using MVC_Project.Entities.DetailsEntities;
using MVC_Project.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Project.Repositories.Classes
{
    public class MembershipRepository(AppDbContext _dbContext) : GenericRepository<Membership>(_dbContext), IMembershipRepository
    {
        public async Task<Membership?> GetLatestCurrentMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AsNoTracking()
                                               .Where(m => m.MemberId == memberId && m.EndDate > now)
                                               .OrderByDescending(m => m.EndDate)
                                               .FirstOrDefaultAsync(ct);
        }

        //public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        //{
        //    return await _dbContext.Memberships.AnyAsync(predicate, ct);
        //}
        public async Task<List<Membership>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbContext.Memberships.AsNoTracking()
                                                                 .Include(m => m.Member)
                                                                 .Include(m => m.Plan);
            if (predicate is not null)
            {
                query = query.Where(predicate);
            }
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }
    }
}
