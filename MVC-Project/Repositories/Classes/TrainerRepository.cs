using Microsoft.EntityFrameworkCore;
using MVC_Project.Contexts;
using MVC_Project.Entities.DetailsEntities;
using MVC_Project.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC_Project.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        //public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        //{
        //    return await _dbContext.Trainers.AsNoTracking().ToListAsync(ct);
        //}

        public async Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Trainers.AsNoTracking()
                .Include(trainer => trainer.Sessions)
                .FirstOrDefaultAsync(trainer => trainer.Id == id, ct);
        }

        //public async Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        //{
        //    return await (tracking
        //        ? _dbContext.Trainers.FirstOrDefaultAsync(predicate, ct)
        //        : _dbContext.Trainers.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        //}

        //public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        //{
        //    return await _dbContext.Trainers.AsNoTracking().AnyAsync(predicate, ct);
        //}

        public async Task<bool> AnySessionAsync(int trainerId, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AsNoTracking().AnyAsync(session => session.TrainerId == trainerId, ct);
        }

        //public async Task<int> AddAsync(Trainer entity, CancellationToken ct = default)
        //{
        //    await _dbContext.Trainers.AddAsync(entity, ct);
        //    return await SaveAsync(ct);
        //}

        //public async Task<int> UpdateAsync(CancellationToken ct = default)
        //{
        //    return await SaveAsync(ct);
        //}

        //public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        //{
        //    _dbContext.Trainers.Remove(trainer);
        //    return await SaveAsync(ct);
        //}

        //private async Task<int> SaveAsync(CancellationToken ct)
        //{
        //    try
        //    {
        //        return await _dbContext.SaveChangesAsync(ct);
        //    }
        //    catch (DbUpdateException ex)
        //    {
        //        Console.WriteLine(ex);
        //        return 0;
        //    }
        //}
    }
}
