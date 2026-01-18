using MovieSeatManagementSystem.Models;

namespace MovieSeatManagementSystem.Database
{
    public static class DataSeeder
    {
        public static void Seed(MovieSeatDBContext context)
        {
            context.Database.EnsureCreated();

            
            if (!context.Show.Any())
            {
                var show = new Show
                {
                    MovieName = "Inception",
                    TotalSeats = 50
                };

                context.Show.Add(show);
                context.SaveChanges();
            }

            var showId = context.Show.First().ShowId;

            // Create Seats if not exists
            if (!context.Seat.Any())
            {
                var seats = new List<Seat>();

                for (int i = 1; i <= 50; i++)
                {
                    seats.Add(new Seat
                    {
                        SeatNumber = "A" + i,
                        ShowId = showId,
                        Status = SeatStatus.Available
                    });
                }

                context.Seat.AddRange(seats);
                context.SaveChanges();
            }
        }
    }
}
