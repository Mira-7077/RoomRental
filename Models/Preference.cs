



using System.ComponentModel.DataAnnotations;

namespace KTMRoomRental.Models
{
    public class Preference
    {
        public int PreferenceId { get; set; }

        public int UserId { get; set; }
        public ApplicationUser? User { get; set; }

        [Required, StringLength(100)]
        public string PreferredArea { get; set; } = "";
    }
}
