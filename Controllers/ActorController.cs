using CinemaBooking2.Data;
using CinemaBooking2.DTO;
using CinemaBooking2.Models;
using CinemaBooking2.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CinemaBooking2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActorController : ControllerBase
    {
        readonly IActorRepo repo;
        readonly IMovieRepo movieRepo;
        public ActorController(IActorRepo actorRepo,IMovieRepo movieRepo)
        {
            repo = actorRepo;
            this.movieRepo = movieRepo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var actors = await repo.GetAll();
            var actor = actors.Where(o => o.Movies.Count > 1).Select(e => new ActorsReadDTO
            {
                Id = e.Id,
                Age = e.Age,
                Name = e.Name,
                Nationality = e.Nationality,
                Movies = e.Movies.Select(e => new MovieReadDTO
                {
                    Id = e.Id,
                    Description = e.Description,
                    Duration = e.Duration,
                    Rating = e.Rating,
                    RelaseTime = e.RelaseTime,
                    Title = e.Title
                }).ToList(),
            }).ToList();
            return Ok(actor);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]ActorCreateDTO dTO)
        {
            var movies = await movieRepo.GetAllAsync();
            var movie = movies.Where(i => dTO.MoviesIds.Contains(i.Id)).ToList();
            if (dTO == null)
                return BadRequest("Invalid data");
            var a = new Actor()
            {
                Name = dTO.Name,
                Age = dTO.Age,
                Nationality = dTO.Nationality,
                Movies = movie
            };
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await repo.Add(a);
            await repo.Save();
            return Ok(dTO);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromBody]ActorCreateDTO dTO,[FromRoute]int id)
        {
            var movies = await movieRepo.GetAllAsync();
            var Actors = await repo.GetAll();
            var actor = Actors.FirstOrDefault(i => i.Id == id);
            if (actor == null)
            {
                return BadRequest();
                
            }
            var Movs = movies.Where(o => dTO.MoviesIds.Contains(o.Id)).ToList();
            actor.Name = dTO.Name;
            actor.Age = dTO.Age;
            actor.Nationality = dTO.Nationality;
            foreach (var movie in Movs)
            {
                if (!actor.Movies.Any(o=>o.Id == movie.Id))
                {
                    actor.Movies.Add(movie);
                }
            }
            repo.Update(actor);
            await repo.Save();
            return Ok(dTO);
        }
    }
}
