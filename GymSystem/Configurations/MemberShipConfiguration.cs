using GymSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.StartDate)
             .HasDefaultValueSql("GETDATE()");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("MemberShipEndDate", "EndDate > StartDate");
            });

            builder.HasOne(x => x.plan)
                .WithMany(x => x.memberShips)
                .HasForeignKey(x => x.PlanID);

            builder.HasOne(x => x.member)
               .WithMany(x => x.memberShips)
               .HasForeignKey(x => x.MemberID);


        }
    }
}
