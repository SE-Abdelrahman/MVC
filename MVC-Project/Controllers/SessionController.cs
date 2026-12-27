using Microsoft.AspNetCore.Mvc;
using MVC_Project.Services.Interfaces;
using MVC_Project.ViewModels.Sessions;

namespace MVC_Project.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsByIdAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await LoadTrainerOptionsAsync(null, ct);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainerOptionsAsync(model.TrainerId, ct);
                return View(model);
            }

            if (!await _sessionService.CreateSessionAsync(model, ct))
            {
                ModelState.AddModelError(string.Empty,
                    "Session could not be scheduled. Check the date, trainer availability, and capacity.");
                await LoadTrainerOptionsAsync(model.TrainerId, ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session scheduled successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be edited";
                return RedirectToAction(nameof(Index));
            }

            await LoadTrainerOptionsAsync(session.TrainerId, ct);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainerOptionsAsync(model.TrainerId, ct);
                return View(model);
            }

            if (!await _sessionService.UpdateSessionAsync(id, model, ct))
            {
                ModelState.AddModelError(string.Empty,
                    "Session could not be updated. Check the date and trainer availability.");
                await LoadTrainerOptionsAsync(model.TrainerId, ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session updated successfully";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsByIdAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }

            if (session.Status == "Ongoing")
            {
                TempData["ErrorMessage"] = "An ongoing session cannot be deleted";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            if (await _sessionService.DeleteSessionAsync(id, ct))
                TempData["SuccessMessage"] = "Session deleted successfully";
            else
                TempData["ErrorMessage"] = "An ongoing session cannot be deleted";

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadTrainerOptionsAsync(int? selectedTrainerId, CancellationToken ct)
        {
            ViewBag.Trainers = await _sessionService.GetTrainerOptionsAsync(selectedTrainerId, ct);
        }
    }
}
