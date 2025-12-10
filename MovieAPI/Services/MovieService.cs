using Microsoft.EntityFrameworkCore;
using MovieAPI.Data;
using MovieAPI.Dtos;
using MovieAPI.Models;

namespace MovieAPI.Services;

public class MovieService(MovieDbContext context): IMovieService
{
    private static readonly List<Movie> Movies = new List<Movie>
    {
        new Movie
        {
            Id = 1, Title = "Inception", Director = "Christopher Nolan", ReleaseYear = 2010, Genre = "Action",
            Rating = 8.8M
        },
        new Movie
        {
            Id = 2, Title = "The Matrix", Director = "The Wachowskis", ReleaseYear = 1999, Genre = "Action",
            Rating = 8.8M
        },
        new Movie
        {
            Id = 3, Title = "Interstellar", Director = "Christopher Nolan", ReleaseYear = 2014, Genre = "Sci-Fi",
            Rating = 9M
        },
    };

    public async Task<List<MovieResponse>> GetAllMoviesAsync()
        => await context.Movies.Select(m => new MovieResponse
        {
            Id = m.Id,
            Title = m.Title,
            Director = m.Director,
            ReleaseYear = m.ReleaseYear,
            Genre = m.Genre,
            Rating = m.Rating
        }).ToListAsync();

    public async Task<MovieResponse?> GetMovieAsync(int id)
        => await context.Movies
            .Where(m => m.Id == id)
            .Select(m => new MovieResponse
            {
                Id = m.Id,
                Title = m.Title,
                Director = m.Director,
                ReleaseYear = m.ReleaseYear,
                Genre = m.Genre,
                Rating = m.Rating
            })
            .FirstOrDefaultAsync();

    public async Task<MovieResponse> AddMovieAsync(CreateMovieRequest movie)
    {
        var newMovie = new Movie
        {
            Title = movie.Title,
            Director = movie.Director,
            ReleaseYear = movie.ReleaseYear,
            Genre = movie.Genre,
            Rating = movie.Rating
        };

        context.Movies.Add(newMovie);
        await context.SaveChangesAsync();

        return new MovieResponse
        {
            Id = newMovie.Id,
            Title = newMovie.Title,
            Director = newMovie.Director,
            ReleaseYear = newMovie.ReleaseYear,
            Genre = newMovie.Genre,
            Rating = newMovie.Rating
        };
    }

    public async Task<bool> UpdateMovieAsync(int id, UpdateMovieRequest movie)
    {
        var existingMovie = await context.Movies.FindAsync(id);
        if (existingMovie == null) return false;

        existingMovie.Title = movie.Title;
        existingMovie.Director = movie.Director;
        existingMovie.ReleaseYear = movie.ReleaseYear;
        existingMovie.Genre = movie.Genre;
        existingMovie.Rating = movie.Rating;

        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteMovieAsync(int id)
    {
        var movie = await context.Movies.FindAsync(id);
        if (movie == null) return false;

        context.Movies.Remove(movie);
        await context.SaveChangesAsync();
        return true;
    }
}