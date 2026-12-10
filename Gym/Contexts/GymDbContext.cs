using Gym.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Gym.Contexts
{
    public class GymDbContext : DbContext
    {

        public GymDbContext(DbContextOptions options):base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("server=.; Database= GymDb02; Trusted_Connection=True; TrustServerCertificate=True;");
        //}

        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Plan> plans { get; set; }
        public DbSet<session> Sessions { get; set; }

        public DbSet<MemberShip> MembersShips { get; set; }
    }
}
