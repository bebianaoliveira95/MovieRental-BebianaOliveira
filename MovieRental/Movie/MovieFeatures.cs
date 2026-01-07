using Microsoft.EntityFrameworkCore;
using MovieRental.Data;

namespace MovieRental.Movie
{
	public class MovieFeatures : IMovieFeatures
	{
		private readonly MovieRentalDbContext _movieRentalDb;
		public MovieFeatures(MovieRentalDbContext movieRentalDb)
		{
			_movieRentalDb = movieRentalDb;
		}
        public async Task<Movie> Save(Movie movie)
        {
            _movieRentalDb.Movies.Add(movie);
            await _movieRentalDb.SaveChangesAsync();
            return movie;
        }

        public async Task<List<Movie>> GetAll(int page = 1, int pageSize = 50)
        {
            return await _movieRentalDb.Movies
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

    }
}
