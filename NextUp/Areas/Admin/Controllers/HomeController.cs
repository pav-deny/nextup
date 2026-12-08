using Microsoft.AspNetCore.Mvc;
using NextUp.Areas.Admin.Services.Interfaces;
using NextUp.Areas.Admin.ViewModels;

namespace NextUp.Areas.Admin.Controllers
{
    public class HomeController : AdminBaseController
    {
        private readonly IAdminService _adminService;

        public HomeController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        public async Task<IActionResult> Index()
        {
            AdminStatsViewModel stats = await _adminService.GetStatsAsync();
            return View(stats);
        }
    }
}
