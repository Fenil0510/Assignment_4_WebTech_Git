using Microsoft.AspNetCore.Mvc;
using MoviesApp.Models;
using MoviesApp.Repositories;

namespace MoviesApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieRepository _movieRepository;

        public MovieController(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        // GET ALL
        [HttpGet]
        public IActionResult GetAll()
        {
            var movies = _movieRepository.GetAll();
            return Ok(movies);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var movie = _movieRepository.GetById(id);

            if (movie == null)
                return NotFound();

            return Ok(movie);
        }

        // POST (ADD)
        [HttpPost]
        public IActionResult Add(Movie movie)
        {
            _movieRepository.Add(movie);
            _movieRepository.Save();
            return Ok(movie);
        }

        // PUT (UPDATE)
        [HttpPut("{id}")]
        public IActionResult Update(int id, Movie movie)
        {
            if (id != movie.Id)
                return BadRequest();

            _movieRepository.Update(movie);
            _movieRepository.Save();

            return Ok(movie);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _movieRepository.Delete(id);
            _movieRepository.Save();

            return Ok();
        }

        // PAGINATION
        [HttpGet("paged")]
        public IActionResult GetPaged(int pageNumber = 1)
        {
            int pageSize = 5;

            var movies = _movieRepository.GetPaged(pageNumber, pageSize);

            return Ok(movies);
        }
    }
}