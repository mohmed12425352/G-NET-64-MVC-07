using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerFitness.DAL.Entities;

namespace PowerFitness.DAL.Data.Configurations
{
    internal class HealthRecordEntityConfigurations : IEntityTypeConfiguration<HealthRecordEntity>
    {
        public void Configure(EntityTypeBuilder<HealthRecordEntity> builder)
        {
            builder.Property(x => x.Height)
                   .HasPrecision(5, 2);

            builder.Property(x => x.Weight)
                   .HasPrecision(5, 2);

            builder.Property(x => x.BloodType)
                   .HasMaxLength(5);

            builder.Property(x => x.Note)
                   .HasMaxLength(500);
        }
    }
}
