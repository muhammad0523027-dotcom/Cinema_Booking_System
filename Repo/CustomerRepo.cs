using CinemaBooking2.Data;
using CinemaBooking2.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking2.Repo
{
    public class CustomerRepo : GenericRepo<Customer>, ICustomerRepo
    {
        readonly AppDb db;
        public CustomerRepo(AppDb appDb) : base(appDb)
        {
            db = appDb;
        }

        public async Task<IEnumerable<Customer>> GetAll()
        {
            return await db.Customers.Include(o => o.Bookings)
                .ThenInclude(o => o.Screen)
                .ThenInclude(i => i.Movie)
                .Include(o => o.Profile).ToListAsync();
        }
    }
}
