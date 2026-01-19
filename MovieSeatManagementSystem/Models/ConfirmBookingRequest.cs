using System.ComponentModel.DataAnnotations;

namespace MovieSeatManagementSystem.Models
{
    public class ConfirmBookingRequest
    {
        [Required]
        public List<int> SeatIds { get; set; }

        [Required]
        public string UserId { get; set; }
    }
}
