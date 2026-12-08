using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextUp.Common;

namespace NextUp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(RoleNames.Admin)]
    public abstract class AdminBaseController : Controller
    {
    }
}