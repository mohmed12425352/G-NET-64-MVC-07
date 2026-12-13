using PowerFitness.BLL.Services.Interfaces;
using PowerFitness.BLL.ViewModels.AnalyticsViewModels;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Repositories.Interfaces;

namespace PowerFitness.BLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var upcomingSessions = await _unitOfWork.GetRepository<SessionEntity>().CountAsync(s => s.StartDate > now, ct);
            var ongoingSessions = await _unitOfWork.GetRepository<SessionEntity>().CountAsync(s => s.StartDate <= now && s.EndDate >= now, ct);
            var completedSessions = await _unitOfWork.GetRepository<SessionEntity>().CountAsync(s => s.EndDate < now, ct);
            var totalMembers = await _unitOfWork.GetRepository<MemberEntity>().CountAsync(ct: ct);
            var totalTrainers = await _unitOfWork.GetRepository<TrainerEntity>().CountAsync(ct: ct);
            var activeMemberships = await _unitOfWork.GetRepository<MembershipEntity>()
                .GetAllAsync(m => m.CreatedAt <= now && m.EndDate >= now, ct: ct);
            var activeMembers = activeMemberships.Select(m => m.MemberId).Distinct().Count();

            return new AnalyticsViewModel
            {
                TotalMembers = totalMembers,
                TotalTrainers = totalTrainers,
                ActiveMembers = activeMembers,
                UpcomingSessions = upcomingSessions,
                OngoingSessions = ongoingSessions,
                CompletedSessions = completedSessions
            };
        }
    }
}
