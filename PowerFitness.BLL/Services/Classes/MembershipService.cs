using AutoMapper;
using PowerFitness.BLL.Common;
using PowerFitness.BLL.Services.Interfaces;
using PowerFitness.BLL.ViewModels.MembershipViewModels;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Repositories.Interfaces;
using Microsoft.Extensions.Logging;

namespace PowerFitness.BLL.Services.Classes
{
	public class MembershipService(IUnitOfWork unitOfWork, IMapper mapper) : IMembershipService
	{
        public async Task<Result> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            var memberExists = await unitOfWork.GetRepository<MemberEntity>().AnyAsync(m => m.Id == model.MemberId, ct);
            if (!memberExists) return Result.NotFound("Member not found.");

            var plan = await unitOfWork.GetRepository<PlanEntity>().GetByIdAsync(model.PlanId, ct);
            if (plan is null) return Result.NotFound("Plan not found.");
            if (!plan.IsActive) return Result.Fail("Plan is not active.");


            var startDate = model.StartDate ?? DateTime.Now;
            var now = DateTime.Now;

            var hasActive = await unitOfWork.MembershipRepository
                .AnyAsync(m => m.MemberId == model.MemberId && m.CreatedAt <= now && m.EndDate > now, ct);
            if (hasActive) return Result.Fail("Member already has an active membership.");

            var entity = new MembershipEntity
            {
                MemberId = model.MemberId,
                PlanId = plan.Id,
                CreatedAt = startDate,
                EndDate = startDate.AddDays(plan.DurationDays),
            };

            unitOfWork.MembershipRepository.Add(entity);
            var result = await unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed To Create New Membership");
        }

        public async Task<Result> DeleteActiveMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var active = await unitOfWork.MembershipRepository.FirstOrDefaultAsync(
                m => m.MemberId == memberId && m.CreatedAt <= now && m.EndDate > now, tracking: true, ct: ct);

            if (active is null) return Result.NotFound("No active membership for this member.");

            unitOfWork.MembershipRepository.Delete(active);
            var result = await unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed To Delete Membership");
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var memberships = await unitOfWork.MembershipRepository
                .GetAllMembershipsWithMemberAndPlanAsync(m => m.CreatedAt <= now && m.EndDate > now, ct);
            return mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await unitOfWork.GetRepository<PlanEntity>().GetAllAsync(p => p.IsActive, ct: ct);
            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await unitOfWork.GetRepository<MemberEntity>().GetAllAsync(ct: ct);
            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }
	}
}
