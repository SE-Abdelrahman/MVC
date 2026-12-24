using MVC_Project.Entities.DetailsEntities;
using System.Linq.Expressions;

namespace MVC_Project.Repositories.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        //Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default);
        //Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking = false, CancellationToken ct = default);
        //Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);
        Task<bool> AnySessionAsync(int trainerId, CancellationToken ct = default);
        //Task<int> AddAsync(Trainer entity, CancellationToken ct = default);
        //Task<int> UpdateAsync(CancellationToken ct = default);
        //Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);
    }
}
