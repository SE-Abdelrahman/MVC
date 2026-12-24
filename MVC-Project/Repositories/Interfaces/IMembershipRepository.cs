using MVC_Project.Entities.DetailsEntities;
using System.Linq.Expressions;

namespace MVC_Project.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        //Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
