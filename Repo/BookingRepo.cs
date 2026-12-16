using CinemaBooking2.Data;
using CinemaBooking2.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking2.Repo
{
    public class BookingRepo : GenericRepo<Booking>, IBookingRepo
    {
        readonly AppDb db;
        public BookingRepo(AppDb appDb) : base(appDb)
        {
            db = appDb;
        }

        public async Task<IEnumerable<Booking>> GetAll()
        {
            return await db.Bookings.Include(o => o.Screen).ThenInclude(o => o.Movie).Include(o => o.Customer).ToListAsync();
        }
    }
}
