using System;
using BeetleMovies.API.EndpointHandlers;

namespace BeetleMovies.API.Extensions;

public static class EndpointRouteBuilderExtensions
{
    public static void RegisterMoviesEndpoints(this IEndpointRouteBuilder builder)
    {
        var moviesGroup = builder.MapGroup("/movies");
        var moviesGroupWithId = moviesGroup.MapGroup("/{moviesId:int}");
        
        moviesGroupWithId.MapGet("", MoviesHandlers.GetMoviesById).WithName("GetMovies");                                                        

        moviesGroup.MapGet("", MoviesHandlers.GetMoviesAsync);

        moviesGroup.MapPost("" , MoviesHandlers.CreateMoviesAsync);
        
        moviesGroupWithId.MapPut("", MoviesHandlers.UpdateMoviesAsync);   

        moviesGroupWithId.MapDelete("", MoviesHandlers.DeleteMoviesAsync); 
    }

    public static void RegisterDirectorsEndpoints(this IEndpointRouteBuilder builder)
    {
        var directorsGroup = builder.MapGroup("/movies/{moviesId:int}/directors");
        directorsGroup.MapGet("", DirectorsHandlers.GetDirectorsAsync);  

        directorsGroup.MapPost("",() => {throw new NotImplementedException("");});
    }
}
