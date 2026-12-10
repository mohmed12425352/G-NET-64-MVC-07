using Microsoft.AspNetCore.Mvc;
using PowerFitness.BLL.Services.Interfaces;

namespace PowerFitness.PL.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAnalyticsService _analyticsService;

        public HomeController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _analyticsService.GetAnalyticsDataAsync(ct));
    }
}
