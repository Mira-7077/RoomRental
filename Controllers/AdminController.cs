

using Microsoft.AspNetCore.Mvc;

namespace KTMRoomRental.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

