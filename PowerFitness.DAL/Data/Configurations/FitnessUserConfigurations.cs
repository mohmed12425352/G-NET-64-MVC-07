using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PowerFitness.DAL.Entities;

namespace PowerFitness.DAL.Data.Configurations
{
    internal class FitnessUserConfigurations<T> : IEntityTypeConfiguration<T> where T : FitnessUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(x => x.Email)
                   .HasColumnType("varchar")
                   .HasMaxLength(100);

            builder.Property(x => x.Phone)
                   .HasColumnType("varchar")
                   .HasMaxLength(11);

            builder.OwnsOne(x => x.Address, addressBuilder =>
            {
                addressBuilder.Property(a => a.Street)
                              .HasColumnType("varchar")
                              .HasMaxLength(30)
                              .HasColumnName("Street");

                addressBuilder.Property(a => a.City)
                              .HasColumnType("varchar")
                              .HasMaxLength(30)
                              .HasColumnName("City");

                addressBuilder.Property(a => a.BuildingNumber)
                              .HasColumnName("BuildingNumber");
            });

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("PowerFitness_EmailCheck", "Email LIKE '_%@_%._%'");
                tb.HasCheckConstraint("PowerFitness_PhoneCheck", "Phone LIKE '01[0125]%' AND LEN(Phone) = 11 AND Phone NOT LIKE '%[^0-9]%'");
            });
        }
    }
}
