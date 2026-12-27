using MVC_Project.Entities.DetailsEntities;

namespace MVC_Project.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default);

        Task<Session?> GetWithTrainerAsync(int id, CancellationToken ct = default);

        Task<bool> HasTrainerConflictAsync(
            int trainerId,
            DateTime startDate,
            DateTime endDate,
            int? excludedSessionId = null,
            CancellationToken ct = default);
    }
}
