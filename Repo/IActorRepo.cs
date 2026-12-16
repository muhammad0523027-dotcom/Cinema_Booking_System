using CinemaBooking2.Models;

namespace CinemaBooking2.Repo
{
    public interface IActorRepo:IGenericRepo<Actor>
    {
        Task<IEnumerable<Actor>> GetAll();
    }
}
