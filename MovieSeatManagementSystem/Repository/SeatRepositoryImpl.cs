using MovieSeatManagementSystem.Database;
using MovieSeatManagementSystem.Models;
using System;

namespace MovieSeatManagementSystem.Repository
{
    public class SeatRepositoryImpl:ISeatRepository
    {
        private readonly MovieSeatDBContext _context;

        public SeatRepositoryImpl(MovieSeatDBContext context)
        {
            _context = context;
        }

        //  HOLD SEATS 
        public bool HoldSeats(int showId, List<int> seatIds, string userId)
        {
            using var transaction = _context.Database.BeginTransaction();

            var seats = _context.Seat
                .Where(s => s.ShowId == showId &&
                            seatIds.Contains(s.SeatId) &&
                            s.Status == SeatStatus.Available)
                .ToList();

            // If any seat is unavailable, fail the operation
            if (seats.Count != seatIds.Count)
                return false;

            foreach (var seat in seats)
            {
                seat.Status = SeatStatus.Held;
                seat.HeldBy = userId;
                seat.HoldExpiryTime = DateTime.UtcNow.AddMinutes(5);
            }

            _context.SaveChanges();
            transaction.Commit();
            return true;
        }

        //  CONFIRM BOOKING 
        public bool ConfirmBooking(List<int> seatIds, string userId)
        {
            using var transaction = _context.Database.BeginTransaction();

            var seats = _context.Seat
                .Where(s => seatIds.Contains(s.SeatId) &&
                            s.Status == SeatStatus.Held &&
                            s.HeldBy == userId &&
                            s.HoldExpiryTime > DateTime.UtcNow)
                .ToList();

            // If any seat is invalid or expired, fail
            if (seats.Count != seatIds.Count)
                return false;

            foreach (var seat in seats)
            {
                seat.Status = SeatStatus.Booked;
                seat.HeldBy = null;
                seat.HoldExpiryTime = null;
            }

            _context.SaveChanges();
            transaction.Commit();
            return true;
        }

        //  RELEASE EXPIRED SEATS 
        public void ReleaseExpiredSeats()
        {
            var expiredSeats = _context.Seat
                .Where(s => s.Status == SeatStatus.Held &&
                            s.HoldExpiryTime < DateTime.UtcNow)
                .ToList();

            foreach (var seat in expiredSeats)
            {
                seat.Status = SeatStatus.Available;
                seat.HeldBy = null;
                seat.HoldExpiryTime = null;
            }

            _context.SaveChanges();
        }

        //  SEAT COUNTS 
        public int GetAvailableSeats(int showId)
        {
            return _context.Seat
                .Count(s => s.ShowId == showId &&
                            s.Status == SeatStatus.Available);
        }

        public int GetHeldSeats(int showId)
        {
            return _context.Seat
                .Count(s => s.ShowId == showId &&
                            s.Status == SeatStatus.Held);
        }

        public int GetBookedSeats(int showId)
        {
            return _context.Seat
                .Count(s => s.ShowId == showId &&
                            s.Status == SeatStatus.Booked);
        }
    }
}
    
