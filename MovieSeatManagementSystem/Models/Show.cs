using System.ComponentModel.DataAnnotations;

namespace MovieSeatManagementSystem.Models
{
    public class Show
    {
        public int ShowId { get; set; }

        [Required(ErrorMessage = "Movie name is required")]
        [StringLength(100, ErrorMessage = "Movie name cannot exceed 100 characters")]
        public string MovieName { get; set; }

        [Range(1, 500, ErrorMessage = "Total seats must be between 1 and 500")]
        public int TotalSeats { get; set; }
    }
}
