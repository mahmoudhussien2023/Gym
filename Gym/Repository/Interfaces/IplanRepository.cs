using Gym.Entities;

namespace Gym.Repository.Interfaces
{
    public interface IplanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct=default);

        Task<Plan?> GetByIdAsync (int id, CancellationToken ct= default);

        Task<int> UpdateChanges(CancellationToken ct = default);
    }
}
