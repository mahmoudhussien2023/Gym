using Gym.Contexts;
using Gym.Entities;
using Gym.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Repository.Classes
{
    public class MemberShipRepository : IMembershipRepository
    {

        private readonly GymDbContext _context;

        public MemberShipRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> Predicate, CancellationToken ct = default)
        {
          return await  _context.MembersShips.AnyAsync(Predicate, ct);
        }
    }
}
