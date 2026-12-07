using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextUp.Services.Interfaces;
using NextUp.ViewModels;
using NextUp.ViewModels.Dashboard;
using System.Diagnostics;

namespace NextUp.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IDashboardService _dashboardService;

        public HomeController(ILogger<HomeController> logger, IDashboardService dashboardService)
        {
            _logger = logger;
            _dashboardService = dashboardService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(DateTime? date)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return View("Landing");
            }

           DashboardViewModel model = await _dashboardService.GetAsync(UserId, User.Identity!.Name!, date);
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
