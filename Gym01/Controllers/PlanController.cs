using Gym01.Contexts;
using Gym01.Entities;
using Gym01.Repositories.Interfaces;
using Gym01.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym01.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanController(IPlanRepository planRepo, IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetAllAsync();

            var planVM = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });

            return View(planVM);
        }

        #region Edit Actions
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var HasMemberships = await membershipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships)
            {
                return RedirectToAction(nameof(Index));
            }

            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };

            return View(PlanVM);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct)
        {
            var planDB = await planRepo.GetByIdAsync(id);
            if (planDB == null || !planDB.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var HasMemberships = await membershipRepo
            .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships)
            {
                return RedirectToAction(nameof(Index));
            }

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;

            var result = await planRepo.UpdateAsync(ct);
            if (result > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Failed to Update Plan, Try Again Later...");
            return View(plan);
        }
        #endregion
    }
}
