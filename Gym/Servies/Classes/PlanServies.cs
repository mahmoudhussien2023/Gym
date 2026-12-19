using Gym.Entities;
using Gym.Repository.Classes;
using Gym.Repository.Interfaces;
using Gym.Servies.interfaces;
using Gym.ViewModel.Plan;

namespace Gym.Servies.Classes
{
    public class PlanServies : IPlanServies
    {
        private readonly IplanRepository _planRepository;
        private readonly IMembershipRepository _MembershipRepository;

        public PlanServies(IplanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _MembershipRepository = membershipRepository;
        }

        public IMembershipRepository MembershipRepository { get; }

        public async Task<IEnumerable<PlanViewModels>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var Plans = await _planRepository.GetAllAsync();

            var planViewModels = Plans.Select(p => new PlanViewModels()
            {
                Price = p.Price,
                Description = p.Description,
                Name = p.Name,
                Id = p.Id,
                IsActive = p.IsActive,
                DurationDays = p.DurationDays,
            });
            return planViewModels;
        }

        public async Task<EditPlanViewModel?> GetPlantToUpdateAsync(int id, CancellationToken ct = default)
        {
            var Plan = await _planRepository.GetByIdAsync(id, ct);

            if (Plan is null && !Plan.IsActive) return null;
           
            var flag = await _MembershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate >= DateTime.Now);

            if (flag) return null;
            

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = Plan.Name,
                Description = Plan.Description,
                DurationDays = Plan.DurationDays,
                Price = Plan.Price,
            };
            return planViewModel;   
        }

        public async Task<bool> ToggleActiveationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null) return false;
            var flag = await _MembershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate >= DateTime.Now);
            if(flag) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdateAt = DateTime.Now;

          return await  _planRepository.UpdateChanges(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel ViewModel, CancellationToken ct = default)
        {
           
            var planFromDb = await _planRepository.GetByIdAsync(id, ct);
            if (planFromDb is null && !planFromDb.IsActive) return false;
         

            var FlagFromDb = await _MembershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);
            if (FlagFromDb) return false;
            

            planFromDb.Price = ViewModel.Price;
            planFromDb.Description = ViewModel.Description;
            planFromDb.DurationDays = ViewModel.DurationDays;
            planFromDb.UpdateAt = DateTime.Now;

            var Result = await _planRepository.UpdateChanges(ct);
            if (Result > 0) return true;
            return false;
          

           
        }
    }

  
}
