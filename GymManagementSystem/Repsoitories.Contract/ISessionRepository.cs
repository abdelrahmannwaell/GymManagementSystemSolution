using GymManagementSystemOnline.Entities;
using System.Linq.Expressions;

namespace GymManagementSystemOnline.Repsoitories.Contract
{
    public interface ISessionRepository:IGenericRepository<Session>
    {

        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(Expression<Func<Session, bool>>? predicate = null, CancellationToken ct = default);
        Task<Session?> GetSessionWithTrainerAsync(int sessionId, CancellationToken ct = default);
    }
}
