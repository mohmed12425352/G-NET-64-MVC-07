using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerFitness.DAL.Entities;

namespace PowerFitness.DAL.Data.Configurations
{
    internal class TrainerConfigurations : FitnessUserConfigurations<TrainerEntity>, IEntityTypeConfiguration<TrainerEntity>
    {
        public new void Configure(EntityTypeBuilder<TrainerEntity> builder)
        {
            builder.Property(x => x.CreatedAt)
                   .HasColumnName("HireDate")
                   .HasDefaultValueSql("GETDATE()");

            base.Configure(builder);
        }
    }
}
