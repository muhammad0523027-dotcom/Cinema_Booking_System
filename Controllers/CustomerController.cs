using CinemaBooking2.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        readonly ICustomerRepo repo;
        public CustomerController(ICustomerRepo customerRepo)
        {
            repo = customerRepo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var customers = await repo.GetAll();
            var customer = customers.Select(o => new
            {
                Id = o.Id,
                Name = o.Name,
                Email = o.Email,
                phone = o.Phone,
                profile = o.Profile,
                pastBookings = o.Bookings.Where(o => o.BookingDate < DateTime.Now).Select(b => new
                {
                    Id = b.Id,
                    date = b.BookingDate,
                    seatNum = b.SeatNumber
                }),
                Bookings = o.Bookings.Count(),
                movies = o.Bookings.Where(o=>o.Screen.Movie.RelaseTime == DateTime.Today).Select(p => new
                {
                    id = p.Id,
                    screen_num = p.Screen.ScreenNumber,
                    movieTitle = p.Screen.Movie.Title,
                })
            }).ToList();
            return Ok(customer);
        }
    }
}
