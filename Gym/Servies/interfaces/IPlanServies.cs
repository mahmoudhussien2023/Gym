using Gym.ViewModel.Plan;

namespace Gym.Servies.interfaces
{
    public interface IPlanServies
    {
        Task<IEnumerable<PlanViewModels>> GetAllPlanAsync(CancellationToken ct = default);

        Task<EditPlanViewModel?> GetPlantToUpdateAsync(int id , CancellationToken ct= default);

       Task<bool> UpdatePlanAsync (int id ,EditPlanViewModel ViewModel, CancellationToken ct= default);

        Task<bool> ToggleActiveationAsync(int id, CancellationToken ct = default);
    }
}
