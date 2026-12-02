using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.CreateAt).HasDefaultValueSql("GETDATE()");
            builder.Property(p => p.price)
               .HasPrecision(10, 2);

            builder.ToTable(p =>
            {
                p.HasCheckConstraint("Ck_DurationDaysConstrain", "DurationDays Between 1 And 365");
            });
        }
    }
}
