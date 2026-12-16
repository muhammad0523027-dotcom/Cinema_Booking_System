using CinemaBooking2.Data;
using CinemaBooking2.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking2.Repo
{
    public class MovieRepo : GenericRepo<Movie>, IMovieRepo
    {
        readonly AppDb db;
        public MovieRepo(AppDb appDb) : base(appDb)
        {
            db = appDb;
        }

        public async Task<IEnumerable<Movie>> GetAll()
        {
            return await db.Movies.Include(o => o.Actors).Include(o => o.Screens).ToListAsync();
        }

        public async Task<Movie?> GetTitle(string title)
        {
            return await db.Movies.FirstOrDefaultAsync(i => i.Title == title);
        }
    }
}
