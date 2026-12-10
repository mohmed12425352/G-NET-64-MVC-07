using Microsoft.EntityFrameworkCore;
using PowerFitness.DAL.Data.Contexts;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Repositories.Interfaces;
using System.Linq.Expressions;

namespace PowerFitness.DAL.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<MembershipEntity>, IMembershipRepository
    {
        private readonly PowerFitnessDbContext _dbContext;

        public MembershipRepository(PowerFitnessDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<MembershipEntity>> GetAllMembershipsWithMemberAndPlanAsync(
            Expression<Func<MembershipEntity, bool>>? predicate = null,
            CancellationToken ct = default)
        {
            IQueryable<MembershipEntity> query = _dbContext.Memberships
                .AsNoTracking()
                .Include(m => m.Plan)
                .Include(m => m.Member);

            if (predicate is not null)
                query = query.Where(predicate);

            return await query.ToListAsync(ct);
        }
    }
}
