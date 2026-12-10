using Gym.Entities;
using System.Linq.Expressions;

namespace Gym.Repository.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool > AnyAsync (Expression<Func<MemberShip , bool>> Predicate , CancellationToken ct=default);
    }
}
