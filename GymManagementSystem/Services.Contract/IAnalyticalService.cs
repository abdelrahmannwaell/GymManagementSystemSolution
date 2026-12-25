using GymManagementSystemOnline.ViewModels.AnalyticsViewModels;

namespace GymManagementSystemOnline.Services.Contract
{
    public interface IAnalyticalService
    {
        Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken ct = default);
    }
}
