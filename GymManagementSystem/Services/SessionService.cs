using AutoMapper;
using GymManagement.ViewModels.SessionViewModels;
using GymManagementSystemOnline.Entities;
using GymManagementSystemOnline.Repsoitories.Contract;
using GymManagementSystemOnline.Services.Contract;

namespace GymManagementSystemOnline.Services
{
    public class SessionService:ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepository,IGenericRepository<Trainer> trainerRepository,IMapper mapper)
        {
           _sessionRepository = sessionRepository;
           _trainerRepository = trainerRepository;
           _mapper = mapper;
        }
        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllSessionsWithTrainerAsync(ct: ct); // already ordered by StartDate desc
            return _mapper.Map<List<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionWithTrainerAsync(sessionId, ct);
            return session is null ? null : _mapper.Map<SessionViewModel>(session);
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s=>s.Id==sessionId,ct:ct);
            if (session is null || session.StartDate <= DateTime.Now) return null;
            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var isValid = await ValidateScheduleAsync(model.TrainerId, model.StartDate, model.EndDate, excludeSessionId: null, ct);
            if (!isValid) return false;

            return await _sessionRepository.AddAsync(_mapper.Map<Session>(model), ct) > 0;
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s=>s.Id==id,true,ct: ct);
            if (session is null) return false;

            if (session.StartDate <= DateTime.Now)
                return false;

            var isValid = await ValidateScheduleAsync(model.TrainerId, model.StartDate, model.EndDate, excludeSessionId: id, ct);
            if (!isValid) return false;

            _mapper.Map(model, session);
            session.UpdatedAt = DateTime.Now;

            return await _sessionRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveSessionAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == sessionId, true, ct: ct);
            if (session is null) return false;

            if (session.StartDate <= DateTime.Now)
                return false;

            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

        private async Task<bool> ValidateScheduleAsync(int trainerId, DateTime start, DateTime end, int? excludeSessionId, CancellationToken ct)
        {
            if (start <= DateTime.Now) return false;
            if (end <= start) return false;

            if (!await _trainerRepository.AnyAsync(t => t.Id == trainerId, ct))
                return false;

            // Two sessions overlap when each one starts before the other ends.
            var overlaps = await _sessionRepository.AnyAsync(s => s.TrainerId == trainerId
                                                              && s.Id != excludeSessionId
                                                              && s.StartDate < end
                                                              && start < s.EndDate, ct);
            return overlaps ? false : true;
        }
    }
}
