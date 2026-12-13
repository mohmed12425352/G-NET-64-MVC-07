using Microsoft.EntityFrameworkCore;
using PowerFitness.DAL.Data.Contexts;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Repositories.Interfaces;
using System.Linq.Expressions;

namespace PowerFitness.DAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<SessionEntity>, ISessionRepository
    {
        private readonly PowerFitnessDbContext _dbContext;

        public SessionRepository(PowerFitnessDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<SessionEntity>> GetAllSessionsWithTrainerAndCategoryAsync(
            Expression<Func<SessionEntity, bool>>? predicate = null,
            CancellationToken ct = default)
        {
            IQueryable<SessionEntity> query = _dbContext.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .Include(s => s.Category);

            if (predicate is not null)
                query = query.Where(predicate);

            return await query.ToListAsync(ct);
        }

        public Task<int> GetCountOfBookedSlotsAsync(int sessionId, CancellationToken ct = default)
            => _dbContext.Bookings.AsNoTracking().CountAsync(b => b.SessionId == sessionId, ct);

        public async Task<Dictionary<int, int>> GetBookedSlotCountsBySessionIdsAsync(IEnumerable<int> sessionIds, CancellationToken ct = default)
        {
            var ids = sessionIds.Distinct().ToList();
            if (ids.Count == 0)
                return new Dictionary<int, int>();

            return await _dbContext.Bookings
                .AsNoTracking()
                .Where(b => ids.Contains(b.SessionId))
                .GroupBy(b => b.SessionId)
                .Select(g => new { SessionId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.SessionId, x => x.Count, ct);
        }

        public Task<SessionEntity?> GetSessionWithTrainerAndCategoryAsync(int sessionId, CancellationToken ct = default)
            => _dbContext.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .FirstOrDefaultAsync(s => s.Id == sessionId, ct);
    }
}
