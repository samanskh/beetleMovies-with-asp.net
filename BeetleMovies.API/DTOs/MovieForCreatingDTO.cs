using System.ComponentModel.DataAnnotations;

namespace BeetleMovies.API.DTOs;

public class MovieForCreatingDTO
{
    [Required, StringLength(100)]
    public required string Title { get; set; }
    [Range(1, 9999)]
    public int Year { get; set; }
    [Range(0, 10)]
    public double Rating { get; set; }
}
