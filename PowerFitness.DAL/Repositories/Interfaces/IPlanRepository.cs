using PowerFitness.DAL.Entities;

namespace PowerFitness.DAL.Repositories.Interfaces
{
    public interface IPlanRepository : IGenericRepository<PlanEntity>
    {
        Task<IEnumerable<PlanEntity>> GetActivePlansAsync(CancellationToken ct = default);
    }
}
