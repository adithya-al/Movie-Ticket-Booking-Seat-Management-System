using Microsoft.AspNetCore.Mvc;
using MovieSeatManagementSystem.Models;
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
        public IActionResult HoldSeats([FromBody] HoldSeatsRequest request)
        {
            if (request.SeatIds == null || request.SeatIds.Count == 0)
                return BadRequest("Seat list cannot be empty");

            var result = _seatRepository.HoldSeats(
                request.ShowId,
                request.SeatIds,
                request.UserId
            );

            if (!result)
                return Conflict("Some seats are already held or booked");

            return Ok("Seats held successfully");
        }

        // CONFIRM BOOKING
        [HttpPost("confirm")]
        public IActionResult ConfirmBooking([FromBody] ConfirmBookingRequest request)
        {
            var result = _seatRepository.ConfirmBooking(
                request.SeatIds,
                request.UserId
            );

            if (!result)
                return BadRequest("Booking failed");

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
