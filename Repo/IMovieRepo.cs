using CinemaBooking2.Models;

namespace CinemaBooking2.Repo
{
    public interface IMovieRepo:IGenericRepo<Movie>
    {
        Task<IEnumerable<Movie>> GetAll();
        Task<Movie?> GetTitle(string title);
    }
}
