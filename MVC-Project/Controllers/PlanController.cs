using Microsoft.AspNetCore.Mvc;
using MVC_Project.Services.Interfaces;
using MVC_Project.ViewModels.Plans;

namespace MVC_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plansViewModels = await _planService.GetAllPlansAsync(ct);
            return View(plansViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var planViewModel = await _planService.GetPlanByIdToUpdateAsync(id, ct);
            if (planViewModel is null)
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedPlan);

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan edited successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Plan failed to be edited");
                return View(updatedPlan);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan status changed";
            else
                TempData["ErrorMessage"] = "Failed to change plan status";

            return RedirectToAction(nameof(Index));
        }
    }
}
