using Gym.Contexts;
using Gym.Entities;
using Gym.Repository.Classes;
using Gym.Repository.Interfaces;
using Gym.Servies.interfaces;
using Gym.ViewModel.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers
{

    public class PlansController : Controller
    {
        private readonly IPlanServies _planServies;

        public PlansController(IPlanServies PlanServies)
        {
            _planServies = PlanServies;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var planViewModels = await _planServies.GetAllPlanAsync(ct);

            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var planViewModel = await _planServies.GetPlantToUpdateAsync(id, ct);
            if (planViewModel is null)
            {
                TempData["ErrorMessage"] = "This is Plan can't be updated";
                return RedirectToAction(nameof(Index));
            }
            return View(planViewModel);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(plan);
            var result = await _planServies.UpdatePlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "This is plan can be update";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to Edit plan");
                return View(plan);
            }
            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {

            var result = await _planServies.ToggleActiveationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Changed Plan Status";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
