using MVC_Project.Entities.DetailsEntities;
using System.Linq.Expressions;

namespace MVC_Project.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        Task<List<Membership>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);
        Task<Membership?> GetLatestCurrentMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);
        //Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
