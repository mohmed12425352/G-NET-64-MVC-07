using PowerFitness.DAL.Entities;

namespace PowerFitness.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        IMembershipRepository MembershipRepository { get; }
        IBookingRepository BookingRepository { get; }
        ISessionRepository SessionRepository { get; }
        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity;
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
