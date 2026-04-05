
using System;
using System.ComponentModel.DataAnnotations;

namespace KTMRoomRental.Models
{
    public class Message
    {
        public int MessageId { get; set; }

        public int SenderId { get; set; }

        public int ReceiverId { get; set; }

        public int RoomId { get; set; }

        [Required, StringLength(2000)]
        public string Text { get; set; }

        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}
