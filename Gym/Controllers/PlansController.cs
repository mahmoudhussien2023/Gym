using Gym.Contexts;
using Gym.Entities;
using Gym.Repository.Classes;
using Gym.Repository.Interfaces;
using Gym.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers
{
    
    public class PlansController : Controller
    {
        private IplanRepository _planRepository;
        private IMembershipRepository _membershipRepository;

        public PlansController(IplanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index ()
        {

      var Plans =   await _planRepository.GetAllAsync();

            var planViewModels = Plans.Select(p => new PlanViewModels()
            {
                Price = p.Price,
                Description = p.Description,
                Name = p.Name,
                Id = p.Id,
                IsActive = p.IsActive,
                DurationDays = p.DurationDays,
            });
            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct= default)
        {
            var Plan = await _planRepository.GetByIdAsync(id,ct);

            if(Plan is null && !Plan.IsActive )
            {
                return RedirectToAction(nameof(Index));
            }
            var flag = await _membershipRepository.AnyAsync(M => M.PlanId  == id && M.EndDate >= DateTime.Now);

            if (flag)
            {
                return RedirectToAction(nameof(Index));
            }

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = Plan.Name,
                Description = Plan.Description,
                DurationDays = Plan.DurationDays,
                Price = Plan.Price,
            };
            return  View(planViewModel);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit (int id,EditPlanViewModel plan, CancellationToken ct= default)
        {

            if (!ModelState.IsValid) { return View(plan); }
            var planFromDb = await _planRepository.GetByIdAsync(id, ct);
            if(planFromDb is null && !planFromDb.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var FlagFromDb = await _membershipRepository.AnyAsync(m=> m.PlanId == id && m.EndDate > DateTime.Now);
            if (FlagFromDb)
            {
                return RedirectToAction(nameof(Index));
            }

            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdateAt = DateTime.Now;

            var Result = await _planRepository.UpdateChanges(ct);
            if(Result > 0)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Failed to Edit plan");
                return View(plan);
        }
    }
}
