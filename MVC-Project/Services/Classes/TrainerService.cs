using AutoMapper;
using MVC_Project.Entities.DetailsEntities;
using MVC_Project.Repositories.Interfaces;
using MVC_Project.Services.Interfaces;
using MVC_Project.ViewModels.Trainers;

namespace MVC_Project.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsByIdAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerByIdAsync(trainerId, ct);
            return trainer is null ? null : _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!isOldEnough)
                return false;

            if (await _trainerRepository.AnyAsync(trainer => trainer.Email == model.Email, ct) ||
                await _trainerRepository.AnyAsync(trainer => trainer.Phone == model.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model);
            trainer.HireDate = DateTime.Now;
            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerByIdToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(trainer => trainer.Id == trainerId, ct: ct);
            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(trainer => trainer.Id == id, tracking: true, ct: ct);
            if (trainer is null)
                return false;

            if (await _trainerRepository.AnyAsync(trainer => trainer.Id != id && trainer.Email == model.Email, ct) ||
                await _trainerRepository.AnyAsync(trainer => trainer.Id != id && trainer.Phone == model.Phone, ct))
                return false;

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.Now;
            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(item => item.Id == trainerId, tracking: true, ct: ct);
            if (trainer is null)
                return false;

            // Session records are kept for schedule history, so any session blocks deletion.
            if (await _trainerRepository.AnySessionAsync(trainerId, ct))
                return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}
