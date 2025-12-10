namespace MovieAPI.Dtos;

public class UpdateMovieRequest
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Director { get; set; }
    public int? ReleaseYear { get; set; }
    public string? Genre { get; set; }
    public decimal? Rating { get; set; }
}