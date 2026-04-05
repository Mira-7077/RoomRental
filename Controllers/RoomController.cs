
using KTMRoomRental.Data;
using KTMRoomRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace KTMRoomRental.Controllers
{
    public class RoomController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public RoomController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        
        public IActionResult Index()
        {
            var landlordId = HttpContext.Session.GetInt32("UserId");
            if (landlordId == null)
                return RedirectToAction("Login", "Account");

            var rooms = _context.Rooms
                .Where(r => r.LandlordId == landlordId.Value)//select only room where landlord match current value
                .ToList();

            return View(rooms);
        }

        
        public IActionResult Create()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            return View();
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Room room, IFormFile ImageFile)
        {
            var landlordId = HttpContext.Session.GetInt32("UserId");
            if (landlordId == null)
                return RedirectToAction("Login", "Account");

            room.LandlordId = landlordId.Value;

            if (ImageFile != null && ImageFile.Length > 0)
            {
                string folder = Path.Combine(_environment.WebRootPath, "uploads");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                ImageFile.CopyTo(stream);

                room.ImagePath = "/uploads/" + fileName;
            }

            _context.Rooms.Add(room);
            _context.SaveChanges();

            TempData["Success"] = "Room added successfully!";
            return RedirectToAction("Index");
        }

        
        
        
        public IActionResult Edit(int id)
        {
            var landlordId = HttpContext.Session.GetInt32("UserId");
            if (landlordId == null)
                return RedirectToAction("Login", "Account");

            var room = _context.Rooms
                .FirstOrDefault(r => r.RoomId == id && r.LandlordId == landlordId.Value);

            if (room == null)
                return NotFound();

            return View(room);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Room room, IFormFile? ImageFile)
        {
            var landlordId = HttpContext.Session.GetInt32("UserId");
            if (landlordId == null)
                return RedirectToAction("Login", "Account");

            var existing = _context.Rooms
                .FirstOrDefault(r => r.RoomId == room.RoomId && r.LandlordId == landlordId.Value);

            if (existing == null)
                return NotFound();

            existing.Title = room.Title;
            existing.Location = room.Location;
            existing.Category = room.Category;
            existing.Rent = room.Rent;
            existing.Description = room.Description;
            existing.Latitude = room.Latitude;
            existing.Longitude = room.Longitude;

            if (ImageFile != null && ImageFile.Length > 0)
            {
                string folder = Path.Combine(_environment.WebRootPath, "uploads");
                string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(folder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                ImageFile.CopyTo(stream);

                existing.ImagePath = "/uploads/" + fileName;
            }

            _context.SaveChanges();
            TempData["Success"] = "Room updated successfully!";
            return RedirectToAction("Index");
        } 
        
        
        public IActionResult Delete(int id)
        {
            var landlordId = HttpContext.Session.GetInt32("UserId");
            if (landlordId == null)
                return RedirectToAction("Login", "Account");

            var room = _context.Rooms
                .FirstOrDefault(r => r.RoomId == id && r.LandlordId == landlordId.Value);

            if (room == null)
                return NotFound();

            return View(room);
        }

        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var landlordId = HttpContext.Session.GetInt32("UserId");
            if (landlordId == null)
                return RedirectToAction("Login", "Account");

            var room = _context.Rooms
                .FirstOrDefault(r => r.RoomId == id && r.LandlordId == landlordId.Value);

            if (room == null)
                return NotFound();

            _context.Rooms.Remove(room);
            _context.SaveChanges();

            TempData["Success"] = "Room deleted successfully!";
            return RedirectToAction("Index");
        }


        public IActionResult Browse(string search, int page = 1)
        {
            int pageSize = 5; 

            var rooms = _context.Rooms.AsQueryable();

            
            if (!string.IsNullOrEmpty(search))
            {
                rooms = rooms.Where(r => r.Location.Contains(search));
            }

            
            var totalRooms = rooms.Count();

            var data = rooms
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRooms / pageSize);
            ViewBag.Search = search;

            return View(data);
        }



        public IActionResult Details(int id)
        {
            var room = _context.Rooms.FirstOrDefault(r => r.RoomId == id);
            if (room == null)
                return NotFound();

            var landlord = _context.ApplicationUsers
                .FirstOrDefault(u => u.ApplicationUserId == room.LandlordId);

            ViewBag.OwnerName = landlord?.Name;
            ViewBag.OwnerEmail = landlord?.Email;
            ViewBag.OwnerPhone = landlord?.Phone;

            return View(room);
        }

          
        [HttpPost]
        public IActionResult ContactLandlord(int RoomId, string Message)
        {
            var tenantId = HttpContext.Session.GetInt32("UserId");
            if (tenantId == null)
                return RedirectToAction("Login", "Account");

            var booking = new Booking
            {
                RoomId = RoomId,
                TenantId = tenantId.Value,
                Message = Message,
                Status = "Pending"
            };

            _context.Bookings.Add(booking);
            _context.SaveChanges();

            TempData["Success"] = "Message sent successfully!";
            return RedirectToAction("Details", new { id = RoomId });
        }

        
        public IActionResult Messages()
        {
            var landlordId = HttpContext.Session.GetInt32("UserId");
            if (landlordId == null)
                return RedirectToAction("Login", "Account");

            var messages = _context.Bookings
                .Include(b => b.Room)
                .Include(b => b.Tenant)
                .Where(b => b.Room.LandlordId == landlordId)
                .Select(b => new MessageViewModel
                {
                    BookingId = b.BookingId,
                    RoomId = b.RoomId,
                    RoomTitle = b.Room.Title,
                    TenantId = b.TenantId,
                    TenantName = b.Tenant.Name,
                    Message = b.Message,
                    Status = b.Status
                })
                .ToList();

            return View(messages);
        }

        
        public IActionResult UpdateStatus(int bookingId, string status)
        {
            var booking = _context.Bookings.Find(bookingId);
            if (booking == null)
                return NotFound();

            booking.Status = status;
            _context.SaveChanges();

            return RedirectToAction("Messages");
        }

        
        
       
        public IActionResult Saved()
        {
            return Content("Saved rooms feature coming soon.");
        }
    }
}
