using Microsoft.AspNetCore.Mvc;

namespace NextUp.Areas.Admin.Controllers
{
    public class HomeController : AdminBaseController
    {
        public IActionResult Index() => View();
    }
}
