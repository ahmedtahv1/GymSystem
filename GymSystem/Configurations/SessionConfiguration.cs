using GymSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {

            builder.Property(x => x.CreatedAt)
                 .HasDefaultValueSql("GETDATE()");


            builder.ToTable(t =>
            {
                t.HasCheckConstraint("SessionCapacity", "Capacity between 1 and 25");
                t.HasCheckConstraint("SessionEndDate", "EndDate > StartDate");

            });

            builder.HasOne(x => x.trainer)
                .WithMany(x => x.sessions)
                .HasForeignKey(x => x.TrainerID)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
