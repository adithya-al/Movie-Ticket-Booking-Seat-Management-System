using System.ComponentModel.DataAnnotations;

namespace MovieSeatManagementSystem.Models
{
    public class HoldSeatsRequest
    {
        [Required]
        public int ShowId { get; set; }

        [Required]
        public List<int> SeatIds { get; set; }

        [Required]
        public string UserId { get; set; }
    }
}
