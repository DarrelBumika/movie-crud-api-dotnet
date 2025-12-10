using Microsoft.EntityFrameworkCore;
using MovieAPI.Models;

namespace MovieAPI.Data;

public class MovieDbContext(DbContextOptions<MovieDbContext> options): DbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
}