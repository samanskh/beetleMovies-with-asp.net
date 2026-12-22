using BeetleMovies.API.EndpointHandlers;

namespace BeetleMovies.API.Extensions;

public static class EndpointRouteBuilderExtensions
{
    public static void RegisterMoviesEndpoints(this IEndpointRouteBuilder builder)
    {
        var movies = builder.MapGroup("/movies").WithTags("Movies");
        movies.MapGet("", MoviesHandlers.GetMoviesAsync);
        movies.MapGet("/{moviesId:int}", MoviesHandlers.GetMoviesById).WithName("GetMovies");
        movies.MapPost("", MoviesHandlers.CreateMoviesAsync);
        movies.MapPut("/{moviesId:int}", MoviesHandlers.UpdateMoviesAsync);
        movies.MapDelete("/{moviesId:int}", MoviesHandlers.DeleteMoviesAsync);
    }

    public static void RegisterDirectorsEndpoints(this IEndpointRouteBuilder builder)
    {
        var directors = builder.MapGroup("/movies/{moviesId:int}/directors").WithTags("Directors");
        directors.MapGet("", DirectorsHandlers.GetDirectorsAsync);
        directors.MapPost("", DirectorsHandlers.AddDirectorAsync);
    }
}
