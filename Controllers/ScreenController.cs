using CinemaBooking2.DTO;
using CinemaBooking2.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScreenController : ControllerBase
    {
        readonly IScreenRepo repo;
        public ScreenController(IScreenRepo screenRepo)
        {
            repo = screenRepo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var screens = await repo.GetAll();
            
            var screen = screens.Select(e => new 
            {
                Id = e.Id,
                DescriptionMovie = e.Movie.Description,
                Duration = e.Movie.Duration,
                Capacity = e.Capacity,
                MovieId = e.MovieId,
                MovieName = e.Movie.Title,
                RatingMovie = e.Movie.Rating,
                ScreenNumber = e.ScreenNumber,
                RemenaingSeats = e.Capacity -  e.Bookings.Count
            }).ToList();
            return Ok(screen);
        }
    }
}
