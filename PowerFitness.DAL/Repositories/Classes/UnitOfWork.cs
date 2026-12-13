using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PowerFitness.DAL.Data.Contexts;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Repositories.Interfaces;

namespace PowerFitness.DAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PowerFitnessDbContext _dbContext;
        private readonly Dictionary<Type, object> _repositories = new();

        public UnitOfWork(PowerFitnessDbContext dbContext)
        {
            _dbContext = dbContext;
            MembershipRepository = new MembershipRepository(dbContext);
            BookingRepository = new BookingRepository(dbContext);
            SessionRepository = new SessionRepository(dbContext);
        }

        public IMembershipRepository MembershipRepository { get; }
        public IBookingRepository BookingRepository { get; }
        public ISessionRepository SessionRepository { get; }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity
        {
            var type = typeof(TEntity);
            if (_repositories.TryGetValue(type, out var repo))
                return (IGenericRepository<TEntity>)repo;

            var newRepo = new GenericRepository<TEntity>(_dbContext);
            _repositories[type] = newRepo;
            return newRepo;
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => _dbContext.SaveChangesAsync(ct);

        public Task<IDbContextTransaction> BeginSerializableTransactionAsync(CancellationToken ct = default)
            => _dbContext.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
    }
}
