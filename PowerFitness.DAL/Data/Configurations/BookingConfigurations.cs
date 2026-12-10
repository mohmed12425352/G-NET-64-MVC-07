using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerFitness.DAL.Entities;

namespace PowerFitness.DAL.Data.Configurations
{
    internal class BookingConfigurations : IEntityTypeConfiguration<BookingEntity>
    {
        public void Configure(EntityTypeBuilder<BookingEntity> builder)
        {
            builder.Ignore(x => x.Id);

            builder.Property(x => x.CreatedAt)
                   .HasColumnName("BookingDate")
                   .HasDefaultValueSql("GETDATE()");

            builder.HasKey(x => new { x.SessionId, x.MemberId });

            builder.HasOne(b => b.Member)
                   .WithMany(m => m.MemberSessions)
                   .HasForeignKey(b => b.MemberId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(b => b.Session)
                   .WithMany(s => s.SessionMembers)
                   .HasForeignKey(b => b.SessionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
