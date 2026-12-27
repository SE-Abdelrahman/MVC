using AutoMapper;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_Project.Entities.DetailsEntities;
using MVC_Project.Repositories.Interfaces;
using MVC_Project.Services.Interfaces;
using MVC_Project.ViewModels.Sessions;

namespace MVC_Project.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(
            ISessionRepository sessionRepository,
            ITrainerRepository trainerRepository,
            IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllWithTrainerAsync(ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsByIdAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetWithTrainerAsync(id, ct);
            return session is null ? null : _mapper.Map<SessionViewModel>(session);
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return null;

            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<IEnumerable<SelectListItem>> GetTrainerOptionsAsync(
            int? selectedTrainerId = null,
            CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return trainers
                .OrderBy(trainer => trainer.Name)
                .Select(trainer => new SelectListItem(
                    trainer.Name,
                    trainer.Id.ToString(),
                    trainer.Id == selectedTrainerId));
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            if (model.StartDate <= now || model.EndDate <= model.StartDate || model.Capacity is < 1 or > 25)
                return false;

            if (!await _trainerRepository.AnyAsync(trainer => trainer.Id == model.TrainerId, ct))
                return false;

            if (await _sessionRepository.HasTrainerConflictAsync(model.TrainerId, model.StartDate, model.EndDate, ct: ct))
                return false;

            var session = _mapper.Map<Session>(model);
            return await _sessionRepository.AddAsync(session, ct) > 0;
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(item => item.Id == id, tracking: true, ct: ct);
            if (session is null || session.StartDate <= DateTime.Now)
                return false;

            if (model.StartDate <= DateTime.Now || model.EndDate <= model.StartDate)
                return false;

            if (!await _trainerRepository.AnyAsync(trainer => trainer.Id == model.TrainerId, ct))
                return false;

            if (await _sessionRepository.HasTrainerConflictAsync(
                    model.TrainerId,
                    model.StartDate,
                    model.EndDate,
                    excludedSessionId: id,
                    ct: ct))
                return false;

            _mapper.Map(model, session);
            session.UpdatedAt = DateTime.Now;
            return await _sessionRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null)
                return false;

            var now = DateTime.Now;
            var isOngoing = session.StartDate <= now && session.EndDate > now;
            if (isOngoing)
                return false;

            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }
    }
}
