using MoviesApp.Models;

namespace MoviesApp.Repositories
{
    public interface IMovieRepository
    {
        List<Movie> GetAll();
        Movie GetById(int id);
        void Add(Movie movie);
        void Update(Movie movie);
        void Delete(int id);
        void Save();

        List<Movie> GetPaged(int pageNumber, int pageSize);
    }
}