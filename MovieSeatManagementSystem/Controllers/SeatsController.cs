using Microsoft.AspNetCore.Mvc;
using MovieSeatManagementSystem.Repository;

namespace MovieSeatManagementSystem.Controllers
{
    [ApiController]
    [Route("api/seats")]
    public class SeatsController : ControllerBase
    {
        private readonly ISeatRepository _seatRepository;

        public SeatsController(ISeatRepository seatRepository)
        {
            _seatRepository = seatRepository;
        }

        // HOLD SEATS
        [HttpPost("hold")]
        public IActionResult HoldSeats(
            [FromQuery] int showId,
            [FromBody] List<int> seatIds,
            [FromQuery] string userId)
        {
            if (seatIds == null || seatIds.Count == 0)
                return BadRequest("Seat list cannot be empty");

            var result = _seatRepository.HoldSeats(showId, seatIds, userId);

            if (!result)
                return Conflict("Some seats are already booked or held");

            return Ok("Seats held successfully");
        }

        // CONFIRM BOOKING
        [HttpPost("confirm")]
        public IActionResult ConfirmBooking(
            [FromBody] List<int> seatIds,
            [FromQuery] string userId)
        {
            var result = _seatRepository.ConfirmBooking(seatIds, userId);

            if (!result)
                return BadRequest("Booking failed or seats expired");

            return Ok("Booking confirmed");
        }

        // SEAT STATUS
        [HttpGet("status/{showId}")]
        public IActionResult GetSeatStatus(int showId)
        {
            return Ok(new
            {
                Available = _seatRepository.GetAvailableSeats(showId),
                Held = _seatRepository.GetHeldSeats(showId),
                Booked = _seatRepository.GetBookedSeats(showId)
            });
        }
    }
}
