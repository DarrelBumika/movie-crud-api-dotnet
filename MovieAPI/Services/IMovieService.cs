using MovieAPI.Dtos;
using MovieAPI.Models;

namespace MovieAPI.Services;

public interface IMovieService
{
    Task<List<MovieResponse>> GetAllMoviesAsync();
    Task<MovieResponse?> GetMovieAsync(int id);
    Task<MovieResponse> AddMovieAsync(CreateMovieRequest movie);
    Task<bool> UpdateMovieAsync(int id, UpdateMovieRequest movie);
    Task<bool> DeleteMovieAsync(int id);
}