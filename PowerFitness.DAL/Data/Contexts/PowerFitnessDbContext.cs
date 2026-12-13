using PowerFitness.DAL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace PowerFitness.DAL.Data.Contexts
{
    public class PowerFitnessDbContext : IdentityDbContext<ApplicationUser>
    {
        public PowerFitnessDbContext(DbContextOptions<PowerFitnessDbContext> dbContextOptions) : base(dbContextOptions)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<TrainerEntity> Trainers { get; set; }
        public DbSet<BookingEntity> Bookings { get; set; }
        public DbSet<CategoryEntity> Categories { get; set; }
        public DbSet<HealthRecordEntity> HealthRecords { get; set; }
        public DbSet<MemberEntity> Members { get; set; }
        public DbSet<MembershipEntity> Memberships { get; set; }
        public DbSet<PlanEntity> Plans { get; set; }
        public DbSet<SessionEntity> Sessions { get; set; }
    }
}
