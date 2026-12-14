using GymSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T:GymUser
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

            builder.HasIndex(x => x.Phone).IsUnique();
            builder.HasIndex(x => x.Email).IsUnique();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CheckEmail", "Email Like '_%@_%._%'");
                t.HasCheckConstraint("CheckPhone", "Phone Like '010%' Or Phone Like '011%' Or Phone Like '012%' Or Phone Like '015%'");

            });

            builder.ComplexProperty(x => x.Address);

            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
