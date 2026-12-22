using System.ComponentModel.DataAnnotations;

namespace BeetleMovies.API.DTOs;

public class DirectorForLinkingDTO
{
    [Range(1, int.MaxValue)]
    public int DirectorId { get; set; }
}
