
namespace KTMRoomRental.Models
{
    public class MessageViewModel
    {
        public int BookingId { get; set; }

        public int RoomId { get; set; }

        public string RoomTitle { get; set; }

        public int TenantId { get; set; }

        public string TenantName { get; set; }

        public string Message { get; set; }

        public string Status { get; set; }
    }
}


