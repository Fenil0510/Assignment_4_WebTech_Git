using Microsoft.EntityFrameworkCore;
using MoviesApp.Models;

namespace MoviesApp.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppDbContext _context;

        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }

        // ✅ ADD THIS (MISSING METHOD)
        public List<Movie> GetAll()
        {
            return _context.Movies.ToList();
        }

        public List<Movie> GetPaged(int pageNumber, int pageSize)
        {
            return _context.Movies
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public Movie? GetById(int id)
        {
            return _context.Movies.Find(id);
        }

        public void Add(Movie movie)
        {
            _context.Movies.Add(movie);
        }

        public void Update(Movie movie)
        {
            var trackedEntity = _context.Movies.Local
                .FirstOrDefault(m => m.Id == movie.Id);

            if (trackedEntity != null)
            {
                _context.Entry(trackedEntity).State = EntityState.Detached;
            }

            _context.Entry(movie).State = EntityState.Modified;
        }

        public void Delete(int id)
        {
            var movie = _context.Movies.Find(id);

            if (movie != null)
            {
                _context.Entry(movie).State = EntityState.Deleted;
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}