using CinemaBooking2.Models;

namespace CinemaBooking2.Repo
{
    public interface IBookingRepo:IGenericRepo<Booking>
    {
        Task<IEnumerable<Booking>> GetAll();
    }
}
