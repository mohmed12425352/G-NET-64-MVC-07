using Microsoft.EntityFrameworkCore;
using PowerFitness.DAL.Data.Contexts;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Repositories.Interfaces;

namespace PowerFitness.DAL.Repositories.Classes
{
    public class BookingRepository : GenericRepository<BookingEntity>, IBookingRepository
    {
        private readonly PowerFitnessDbContext _dbContext;

        public BookingRepository(PowerFitnessDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<List<BookingEntity>> GetBySessionIdAsync(int sessionId, CancellationToken ct = default)
            => _dbContext.Bookings
                .AsNoTracking()
                .Include(b => b.Member)
                .Where(b => b.SessionId == sessionId)
                .ToListAsync(ct);
    }
}
