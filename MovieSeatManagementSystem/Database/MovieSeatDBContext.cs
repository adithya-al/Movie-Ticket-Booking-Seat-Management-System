using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieSeatManagementSystem.Models;

namespace MovieSeatManagementSystem.Database
{
    public class MovieSeatDBContext : IdentityDbContext<IdentityUser>
    {
        public MovieSeatDBContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Seat> Seat { get; set; }
        public DbSet<Show> Show { get; set; }
    }
}
