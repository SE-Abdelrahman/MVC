using Microsoft.EntityFrameworkCore;
using MVC_Project.Contexts;
using MVC_Project.Entities.DetailsEntities;
using MVC_Project.Repositories.Interfaces;

namespace MVC_Project.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default)
        {
            return await _dbContext.Sessions
                .AsNoTracking()
                .Include(session => session.Trainer)
                .OrderBy(session => session.StartDate)
                .ToListAsync(ct);
        }

        public async Task<Session?> GetWithTrainerAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Sessions
                .AsNoTracking()
                .Include(session => session.Trainer)
                .FirstOrDefaultAsync(session => session.Id == id, ct);
        }

        public Task<bool> HasTrainerConflictAsync(
            int trainerId,
            DateTime startDate,
            DateTime endDate,
            int? excludedSessionId = null,
            CancellationToken ct = default)
        {
            return _dbContext.Sessions.AnyAsync(session =>
                session.TrainerId == trainerId &&
                (!excludedSessionId.HasValue || session.Id != excludedSessionId.Value) &&
                session.StartDate < endDate &&
                session.EndDate > startDate,
                ct);
        }
    }
}
