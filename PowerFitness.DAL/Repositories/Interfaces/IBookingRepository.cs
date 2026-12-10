using PowerFitness.DAL.Entities;

namespace PowerFitness.DAL.Repositories.Interfaces
{
    public interface IBookingRepository : IGenericRepository<BookingEntity>
    {
        Task<List<BookingEntity>> GetBySessionIdAsync(int sessionId, CancellationToken ct = default);
    }
}
