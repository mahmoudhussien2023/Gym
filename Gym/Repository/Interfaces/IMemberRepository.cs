using Gym.Entities;
using System.Linq.Expressions;

namespace Gym.Repository.Interfaces
{
    public interface IMemberRepository
    {
       Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member> GetByIdAsync(int id, CancellationToken ct = default);

        Task<int> AddAsync (Member entity, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member , bool>>  Predicate , CancellationToken ct = default );

        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool Tracking = false, CancellationToken ct = default);
    }
}
