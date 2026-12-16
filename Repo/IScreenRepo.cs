using CinemaBooking2.Models;

namespace CinemaBooking2.Repo
{
    public interface IScreenRepo:IGenericRepo<Screen>
    {
        Task<IEnumerable<Screen>> GetAll();
    }
}
