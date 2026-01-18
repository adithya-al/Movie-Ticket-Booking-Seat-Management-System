namespace MovieSeatManagementSystem.Repository
{
    public interface ISeatRepository
    {
        // Seat lifecycle operations
        bool HoldSeats(int showId, List<int> seatIds, string userId);
        bool ConfirmBooking(List<int> seatIds, string userId);
        void ReleaseExpiredSeats();

        // Seat status queries
        int GetAvailableSeats(int showId);
        int GetHeldSeats(int showId);
        int GetBookedSeats(int showId);
    }
}
