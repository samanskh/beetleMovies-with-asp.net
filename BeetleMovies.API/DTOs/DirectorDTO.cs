using System;

namespace BeetleMovies.API.DTOs;

public class DirectorDTO
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int MovieId { get; set; }
}
