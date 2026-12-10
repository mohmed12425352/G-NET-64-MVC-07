using Microsoft.EntityFrameworkCore;
using PowerFitness.DAL.Data.Contexts;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Repositories.Interfaces;

namespace PowerFitness.DAL.Repositories.Classes
{
    public class PlanRepository : GenericRepository<PlanEntity>, IPlanRepository
    {
        private readonly PowerFitnessDbContext _dbContext;

        public PlanRepository(PowerFitnessDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<PlanEntity>> GetActivePlansAsync(CancellationToken ct = default)
            => await _dbContext.Plans
                .AsNoTracking()
                .Where(p => p.IsActive)
                .ToListAsync(ct);
    }
}
