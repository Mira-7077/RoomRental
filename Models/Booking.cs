
using System.ComponentModel.DataAnnotations;

namespace KTMRoomRental.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public int RoomId { get; set; }
        public Room? Room { get; set; }

        public int TenantId { get; set; }
        public ApplicationUser? Tenant { get; set; }

        [StringLength(2000)]
        public string? Message { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Pending";
    }
}
