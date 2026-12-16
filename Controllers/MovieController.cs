using CinemaBooking2.DTO;
using CinemaBooking2.Models;
using CinemaBooking2.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        readonly IMovieRepo repo;
        readonly IActorRepo actorRepo;
        public MovieController(IMovieRepo movieRepo,IActorRepo actorRepo)
        {
            repo = movieRepo;
            this.actorRepo = actorRepo;
        }
        [HttpPost]
        public async Task<IActionResult> Create(MovieCreateDTO dTO) 
        {
            var actors = await actorRepo.GetAll();
            var actorsId = actors.Where(i => dTO.ActorIds.Contains(i.Id)).ToList();
            var m = new Movie()
            {
                Title = dTO.Title,
                Description = dTO.Description,
                Duration = dTO.Duration,
                Rating = dTO.Rating,
                RelaseTime = dTO.RelaseTime,
                Actors = actorsId
            };
            var exist = await repo.GetTitle(dTO.Title);
            if (exist != null)
            {
                return BadRequest("The name is not unique");
            }
            if (m.RelaseTime > DateTime.Today)
            {
                return BadRequest("The time is don't realsed");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await repo.Add(m);
            await repo.Save();
            return Ok(dTO);
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var movies = await repo.GetAll();
            var movie = movies.Where(i=>i.RelaseTime > DateTime.Today).Select(e => new MovieReadDTO
            {
                Id = e.Id,
                Description = e.Description,
                Duration = e.Duration,
                Rating = e.Rating,
                RelaseTime = e.RelaseTime,
                Title = e.Title,
                Screens = e.Screens.Select(e => new ScreenReadDTO
                {
                    Id = e.Id,
                    Capacity = e.Capacity,
                    ScreenNumber = e.ScreenNumber,

                }).ToList(),
                Actors = e.Actors.Select(e => new ActorsReadDTO
                {
                    Id = e.Id,
                    Age = e.Age,
                    Name = e.Name,
                    Nationality = e.Nationality
                }).ToList()
            }).OrderByDescending(o=>o.Rating).ToList();
            return Ok(movie);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            var movies = await repo.GetAll();
            var movie = movies.FirstOrDefault(i => i.Id == id);
            if (movie == null)
            {
                return NotFound();
            }
            if (movie.Screens!=null && movie.Screens.Any())
            {
                return BadRequest("This has Active Screen");
            }
            repo.Delete(movie);
            await repo.Save();
            return Ok();

        }
    }
}
