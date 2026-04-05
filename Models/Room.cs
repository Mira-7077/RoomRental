


using System.ComponentModel.DataAnnotations;

namespace KTMRoomRental.Models
{
    public class Room
    {
        [Key]
        public int RoomId { get; set; }

        [Required]
        public string? Title { get; set; }

        public string? Description { get; set; }   // optional

        [Required]
        public decimal Rent { get; set; }

        [Required]
        public string? Location { get; set; }

        [Required]
        public string? Category { get; set; }

        public string? ImagePath { get; set; }

        // ⭐ CORRECT LANDLORD RELATIONSHIP
        public int LandlordId { get; set; }
        public ApplicationUser Landlord { get; set; }

        // ⭐ COORDINATES
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
    }
}
