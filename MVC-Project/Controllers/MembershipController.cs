using Microsoft.AspNetCore.Mvc;
using MVC_Project.Services.Interfaces;
using MVC_Project.ViewModels.Memberships;

namespace MVC_Project.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _membershipService.GetAllMembershipsAsync(ct));

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            var model = await _membershipService.GetCreateMembershipViewModelAsync(ct);
            if (memberId.HasValue)
                model.MemberId = memberId.Value;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadCreateOptionsAsync(model, ct);
                return View(model);
            }

            if (!await _membershipService.CreateMembershipAsync(model, ct))
            {
                ModelState.AddModelError(string.Empty, "Membership could not be created.");
                await LoadCreateOptionsAsync(model, ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Membership created successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            if (await _membershipService.CancelMembershipAsync(id, ct))
            {
                TempData["SuccessMessage"] = "Membership cancelled successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "No active or upcoming membership was found to cancel";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCreateOptionsAsync(CreateMembershipViewModel model, CancellationToken ct)
        {
            var options = await _membershipService.GetCreateMembershipViewModelAsync(ct);
            model.Members = options.Members;
            model.Plans = options.Plans;
        }
    }
}