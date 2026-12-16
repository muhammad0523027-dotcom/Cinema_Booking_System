using CinemaBooking2.Data;
using CinemaBooking2.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking2.Repo
{
    public class ScreenRepo : GenericRepo<Screen>, IScreenRepo
    {
        readonly AppDb db;
        public ScreenRepo(AppDb appDb) : base(appDb)
        {
            db = appDb;
        }

        public async Task<IEnumerable<Screen>> GetAll()
        {
            return await db.Screens.Include(o => o.Movie).Include(o => o.Bookings).ToListAsync();
        }
    }
}
