using PowerFitness.BLL.ViewModels.AnalyticsViewModels;

namespace PowerFitness.BLL.Services.Interfaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default);
    }
}
