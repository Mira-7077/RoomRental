using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace KTMRoomRental.Controllers
{
    public class TenantController : Controller
    {
        public IActionResult Index()
        {
            var name = HttpContext.Session.GetString("UserName") ?? "Tenant";
            ViewBag.UserName = name;
            return View();
        }
    }
}
