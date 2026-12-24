using Microsoft.EntityFrameworkCore;
using MVC_Project.Contexts;
using MVC_Project.Entities.DetailsEntities;
using MVC_Project.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Project.Repositories.Classes
{
    public class MembershipRepository(AppDbContext _dbContext) : GenericRepository<Membership>(_dbContext), IMembershipRepository
    {
        //public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        //{
        //    return await _dbContext.Memberships.AnyAsync(predicate, ct);
        //}
    }
}