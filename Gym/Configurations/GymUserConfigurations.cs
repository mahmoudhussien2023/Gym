using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym.Configurations
{
    public class GymUserConfigurations <Tuser> : IEntityTypeConfiguration <Tuser> where Tuser : GymUser
    {

            public void Configure(EntityTypeBuilder<Tuser> builder)
        {
            builder.Property(U => U.Name).HasColumnType("varchar(50)");
            builder.Property(U => U.Email).HasColumnType("varchar(100)");
            builder.Property(U => U.Phone).HasColumnType("varchar(11)");
            builder.ComplexProperty(U => U.adress);
            //builder.OwnsOne(u => u.adress);


            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Ck_EmailConstraint", "Email Like '_%@_%._%'");
                x.HasCheckConstraint("Ck_PhoneConstraint", "Len(Phone) = 11 And (Phone Like '011%' or Phone Like '010%' or Phone Like '012%' or Phone Like '015%' ) ");
            });
        }
    }
}
