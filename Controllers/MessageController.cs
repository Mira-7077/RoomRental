
using KTMRoomRental.Data;
using KTMRoomRental.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace KTMRoomRental.Controllers
{
    public class MessageController : Controller
    {
        private readonly AppDbContext _context;

        public MessageController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpPost]
        public IActionResult Send(int roomId, int receiverId, string text)
        {
            var senderId = HttpContext.Session.GetInt32("UserId");
            if (senderId == null) return RedirectToAction("Login", "Account");

            var msg = new Message
            {
                SenderId = senderId.Value,
                ReceiverId = receiverId,
                RoomId = roomId,
                Text = text
            };

            _context.Messages.Add(msg);
            _context.SaveChanges();

            return RedirectToAction("Chat", new { roomId = roomId, user2 = receiverId });
        }

        
        public IActionResult Chat(int roomId, int user2)
        {
            var user1 = HttpContext.Session.GetInt32("UserId");
            if (user1 == null) return RedirectToAction("Login", "Account");

            var messages = _context.Messages
                .Where(m => m.RoomId == roomId &&
                       ((m.SenderId == user1 && m.ReceiverId == user2) ||
                        (m.SenderId == user2 && m.ReceiverId == user1)))
                .OrderBy(m => m.SentAt)
                .ToList();

            ViewBag.RoomId = roomId;
            ViewBag.User2 = user2;

            return View(messages);
        }
    }
}
