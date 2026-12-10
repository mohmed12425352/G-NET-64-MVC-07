using PowerFitness.DAL.Entities;
using System.Linq.Expressions;

namespace PowerFitness.DAL.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<MembershipEntity>
    {
        Task<List<MembershipEntity>> GetAllMembershipsWithMemberAndPlanAsync(
            Expression<Func<MembershipEntity, bool>>? predicate = null,
            CancellationToken ct = default);
    }
}
