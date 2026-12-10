using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerFitness.DAL.Entities;

namespace PowerFitness.DAL.Data.Configurations
{
    internal class MemberConfigurations : FitnessUserConfigurations<MemberEntity>, IEntityTypeConfiguration<MemberEntity>
    {
        public new void Configure(EntityTypeBuilder<MemberEntity> builder)
        {
            builder.Property(x => x.CreatedAt)
                   .HasColumnName("JoinDate")
                   .HasDefaultValueSql("GETDATE()");

            builder.HasOne(m => m.HealthRecord)
                   .WithOne(hr => hr.Member)
                   .HasForeignKey<HealthRecordEntity>(hr => hr.MemberId);

            base.Configure(builder);
        }
    }
}
