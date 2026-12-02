using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configurations
{
    public class MemberShipConfigurations : IEntityTypeConfiguration<MemberShip>
    {
        public  void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Property(M => M.CreateAt).HasDefaultValueSql("GetDate()");
        }
    }
}
