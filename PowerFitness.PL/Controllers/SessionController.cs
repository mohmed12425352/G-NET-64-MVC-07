using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PowerFitness.BLL.Services.Interfaces;
using PowerFitness.BLL.ViewModels.SessionViewModels;

namespace PowerFitness.PL.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateDropdownsAsync(ct);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(ct);
                return View(model);
            }

            var result = await _sessionService.CreateSessionAsync(model, ct);
            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Error;
                await PopulateDropdownsAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session created successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id cannot be 0 or negative.";
                return RedirectToAction(nameof(Index));
            }

            var session = await _sessionService.GetSessionByIdAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id cannot be 0 or negative.";
                return RedirectToAction(nameof(Index));
            }

            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found or cannot be edited.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateTrainersDropdownAsync(ct);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainersDropdownAsync(ct);
                return View(model);
            }

            var result = await _sessionService.UpdateSessionAsync(id, model, ct);
            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Error;
                await PopulateTrainersDropdownAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id cannot be 0 or negative.";
                return RedirectToAction(nameof(Index));
            }

            var session = await _sessionService.GetSessionByIdAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.SessionId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _sessionService.RemoveSessionAsync(id, ct);
            if (!result.Success)
                TempData["ErrorMessage"] = result.Error;
            else
                TempData["SuccessMessage"] = "Session deleted successfully!";

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(CancellationToken ct = default)
        {
            var trainers = await _sessionService.GetTrainersForDropDownAsync(ct);
            var categories = await _sessionService.GetCategoriesForDropDownAsync(ct);

            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
            ViewBag.Categories = new SelectList(categories, "Id", "CategoryName");
        }

        private async Task PopulateTrainersDropdownAsync(CancellationToken ct = default)
        {
            var trainers = await _sessionService.GetTrainersForDropDownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }
    }
}
