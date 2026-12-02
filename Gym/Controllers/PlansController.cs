using Gym.Contexts;
using Gym.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers
{
    public class PlansController : Controller
    {
        public async Task<IActionResult> Index ()
        {

            using GymDbContext context = new GymDbContext ();
            var Plans = await context.plans.ToListAsync();
            return View(Plans);
        }
    }
}
