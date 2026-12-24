using MVC_Project.Entities.DetailsEntities;
using System.Linq.Expressions;

namespace MVC_Project.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        //Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

        Task<Member?> GetMemberByIdAsync(int id, DateTime now, CancellationToken ct = default);

        //Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);

        //Task<int> AddAsync(Member entity, CancellationToken ct = default);

        //Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default);

        //Task<int> UpdateAsync(CancellationToken ct = default);

        //Task<int> DeleteAsync(Member member, CancellationToken ct = default);
    }
}