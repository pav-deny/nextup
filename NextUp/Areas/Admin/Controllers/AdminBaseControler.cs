using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextUp.Common;

namespace NextUp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleNames.Admin)]
    public abstract class AdminBaseController : Controller
    {
    }
}