using CinemaBooking2.Data;
using CinemaBooking2.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking2.Repo
{
    public class ActorRepo : GenericRepo<Actor>, IActorRepo
    {
        readonly AppDb db;
        public ActorRepo(AppDb appDb) : base(appDb)
        {
            db = appDb;
        }

        public async Task<IEnumerable<Actor>> GetAll()
        {
            return await db.Actors.Include(o => o.Movies).ToListAsync();
        }
    }
}
