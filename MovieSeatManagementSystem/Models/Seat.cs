using System;
using System.ComponentModel.DataAnnotations;

namespace MovieSeatManagementSystem.Models
{
    public class Seat
    {
        public int SeatId { get; set; }

        [Required(ErrorMessage = "ShowId is required")]
        public int ShowId { get; set; }

        [Required(ErrorMessage = "Seat number is required")]
        [RegularExpression(@"^[A-Z]\d{1,2}$",
            ErrorMessage = "Seat number must be like A1, A10, B5")]
        public string SeatNumber { get; set; }

        [Required]
        public SeatStatus Status { get; set; } = SeatStatus.Available;

        [StringLength(50, ErrorMessage = "HeldBy cannot exceed 50 characters")]
        public string? HeldBy { get; set; }

        public DateTime? HoldExpiryTime { get; set; }
    }
}
