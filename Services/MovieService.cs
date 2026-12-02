using MovieApplication.Data;
using MovieApplication.DTO;
using MovieApplication.Models;


namespace MovieApplication.Services
{
    public class MovieService
    {
        private readonly ApplicationDbContext _context;

        public MovieService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Movie> GetMoviesOrdred()
        {
            return _context.Movies
                .OrderBy(m => m.DateAdded)
                .ThenBy(mbox => mbox.Name)
                .ToList();
        }

        public int GetTotalMovies()
        { return _context.Movies.Count(); }

        public List<MovieGenreDTO> GetMoviesWithGenres()
        {
            var result =
                from m in _context.Movies
                join g in _context.Genres
                on m.GenreId equals g.Id
                select new MovieGenreDTO
                {
                    MovieTitle = m.Name,
                    GenreTitle = g.Name,
                };
            return result.ToList();
        }
    }
}
