using Microsoft.AspNetCore.Mvc;
using MovieAPI.Dtos;
using MovieAPI.Services;
using MovieAPI.Models;

namespace MovieAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class MovieController(IMovieService service) : ControllerBase
{
    // GET
    [HttpGet]
    public async Task<ActionResult<List<MovieResponse>>> GetMovies()
        => Ok(await service.GetAllMoviesAsync());

    // GET by ID
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieResponse>> GetMovie(int id)
    {
        var movie = await service.GetMovieAsync(id);
        return movie is null ? NotFound("Movie Not Found") : Ok(movie);
    }
    
    // POST
    [HttpPost]
    public async Task<ActionResult<MovieResponse>> AddMovie(CreateMovieRequest movie)
    {
        var createdMovie =  await service.AddMovieAsync(movie);
        return CreatedAtAction(nameof(GetMovie), new { id = createdMovie.Id }, createdMovie);
    }
    
    // PUT
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateMovie(int id, UpdateMovieRequest movie)
    {
        var updated = await service.UpdateMovieAsync(id, movie);
        return updated ? NoContent() : NotFound("Movie Not Found");
    }
    
    // DELETE
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteMovie(int id)
    {
        var deleted = await service.DeleteMovieAsync(id);
        return deleted ? NoContent() : NotFound("Movie Not Found");
    }
}