


using System;
using System.ComponentModel.DataAnnotations;

namespace KTMRoomRental.Models
{
    public class ContactMessage
    {
        public int Id { get; set; }

        public int RoomId { get; set; }
        public Room Room { get; set; }

        public int TenantId { get; set; }
        public ApplicationUser Tenant { get; set; }

        public int LandlordId { get; set; }
        public ApplicationUser Landlord { get; set; }

        [Required]
        public string Message { get; set; }

        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}
