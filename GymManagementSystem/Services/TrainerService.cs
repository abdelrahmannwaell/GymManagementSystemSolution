using AutoMapper;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using GymManagementSystemOnline.Services.Contract;
using GymManagementSystemOnline.ViewModels.TrainerViewModels;

namespace GymManagementSystemOnline.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericRepository<Trainer> _trainerRepository;

        //private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;

        public TrainerService(IGenericRepository<Trainer> trainerRepository, ISessionRepository sessionRepository, IMapper mapper)

        {
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, ct: ct);
            return trainer is null ? null : _mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var IsOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!IsOldEnough)
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct))
                return false;
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
                return false;


            var trainer = _mapper.Map<Trainer>(model);
            trainer.HireDate = DateTime.Now;

            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, ct: ct);
            return trainer is null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<bool> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, tracking: true, ct: ct);
            if (trainer is null) return false;

            // Sessions -> Trainer is Restrict, so a trainer with any session (past or future) can't be deleted.
            if (await _sessionRepository.AnyAsync(s => s.TrainerId == trainerId, ct))
                return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }

        public async Task<bool> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, tracking: true, ct: ct);
            if (trainer is null) return false;

            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != trainerId, ct))
                return false;
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != trainerId, ct))
                return false;

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.UtcNow;

            return await _trainerRepository.UpdateAsync(ct) > 0;
        }
    }
}
