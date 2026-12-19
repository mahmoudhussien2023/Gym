using Gym.Servies.interfaces;
using Gym.ViewModel.Members;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberServies _MemberServies;

        public MembersController(IMemberServies memberServies)
        {
            _MemberServies = memberServies;
        }
        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
           var Members = await _MemberServies.GetAllMembersAsync(ct);
            return View(Members);
        }

        public async Task<IActionResult> Details (int id, CancellationToken ct= default)
        {
            var result = await _MemberServies.GetMembersDetailsAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Members Is Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create (CreateMembersViewModel createMembers , CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View (createMembers);

            var result = await _MemberServies.CreateMemberAsync(createMembers, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "email or phone already exsits");
                return View(createMembers);
            }

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Edit (int id, CancellationToken ct = default)
        {
           var result = await _MemberServies.GetMemberToUpdateAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member is Not found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
    }
}
