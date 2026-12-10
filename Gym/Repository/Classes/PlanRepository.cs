using Gym.Contexts;
using Gym.Entities;
using Gym.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Repository.Classes
{
    public class PlanRepository : IplanRepository

    {
        private GymDbContext _dbContext ;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext ;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
          return await _dbContext.plans.FindAsync(id, ct);
        }

        public async Task<int> UpdateChanges(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
