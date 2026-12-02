using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<session>
    {
        public void Configure(EntityTypeBuilder<session> builder)
        {
            builder.Property(s => s.CreateAt).HasColumnName("StartDate").HasDefaultValueSql("GETDATE()");
            builder.ToTable(s =>
            {
                s.HasCheckConstraint("Ck_CapacityConstrain", "Capacity Between 1 And 25");
                s.HasCheckConstraint("Ck_EndDateConstrin", "EndDate > StartDate");
            });

            builder.HasOne(s=> s.Trainers)
                .WithMany(t=> t.Sessions)
                .HasForeignKey(s=>s.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
