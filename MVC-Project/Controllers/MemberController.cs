using Microsoft.AspNetCore.Mvc;
using MVC_Project.Services.Classes;
using MVC_Project.Services.Interfaces;
using MVC_Project.ViewModels.Members;

namespace MVC_Project.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var memberViewModel = await _memberService.GetMemberDetailsByIdAsync(id, ct);
            if (memberViewModel is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(memberViewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);

            if (result == false)
            {
                ModelState.AddModelError("", "A Member can not be created");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
