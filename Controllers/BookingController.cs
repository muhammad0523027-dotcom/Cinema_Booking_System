using CinemaBooking2.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        readonly IBookingRepo repo;
        public BookingController(IBookingRepo bookingRepo)
        {
            repo = bookingRepo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var bookings = await repo.GetAll();
            var booking = bookings.GroupBy(o=>o.Screen.Movie.Id).Select(o => new
            {
                o.Key,
               date = o.Select(o=>o.BookingDate),
              seatnum =  o.Select(o=>o.SeatNumber),
               status =  o.Select(o=>o.Status),
               capacity = o.Select(o=>o.Screen.Capacity),
                screenNumber = o.Select(i=>i.Screen.ScreenNumber),
                MovieTitle = o.Select(r=>r.Screen.Movie.Title),
                Rate = o.Select(e=>e.Screen.Movie.Rating),
                bookingCount = o.Count()
            }).ToList();
            return Ok(booking);

        }
    }
}
