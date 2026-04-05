using System.ComponentModel.DataAnnotations;

namespace KTMRoomRental.Models
{
    public class ApplicationUser
    {
        public int ApplicationUserId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = "";

        [Required, StringLength(255)]
        public string Password { get; set; } = "";

        [Required, StringLength(20)]
        public string Role { get; set; } = "Tenant"; 

        [StringLength(15)]
        public string? Phone { get; set; }
    }
}

