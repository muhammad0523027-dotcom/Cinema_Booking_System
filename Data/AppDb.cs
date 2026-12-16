using CinemaBooking2.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking2.Data
{
    public class AppDb:DbContext
    {
        public AppDb(DbContextOptions<AppDb> options):base(options)
        {
            
        }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerProfile> Profiles { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Actor> Actors { get; set; }
        public DbSet<Screen> Screens { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().HasOne(o => o.Profile).WithOne(o => o.Customer).HasForeignKey<CustomerProfile>(o => o.CustomerId);
            modelBuilder.Entity<Screen>().HasOne(o => o.Movie).WithMany(p => p.Screens).HasForeignKey(o => o.MovieId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Booking>().HasOne(o => o.Customer).WithMany(o => o.Bookings).HasForeignKey(r => r.CustomerId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Screen>().HasMany(o => o.Bookings).WithOne(o => o.Screen).HasForeignKey(o => o.ScreenId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Movie>().HasMany(i => i.Actors).WithMany(o => o.Movies).UsingEntity("MovieActor");

            
        }
    }
}
