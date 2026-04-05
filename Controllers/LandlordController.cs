

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace KTMRoomRental.Controllers
{
    public class LandlordController : Controller
    {
        public IActionResult Index()
        {
            var name = HttpContext.Session.GetString("UserName") ?? "Landlord";
            ViewBag.UserName = name;
            return View();
        }
    }
}
