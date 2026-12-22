using BeetleMovies.API.DBContexts;
using BeetleMovies.API.DTOs;
using BeetleMovies.API.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeetleMovies.API.EndpointHandlers;

public static class MoviesHandlers
{
    public static async Task<Results<NoContent, Ok<IEnumerable<MovieDTO>>>> GetMoviesAsync(
        BeetleMoviesContext context,
        [FromQuery(Name = "movieName")] string? title,
        CancellationToken cancellationToken)
    {
        var movies = context.Movies.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(title))
        {
            var search = title.Trim().ToLowerInvariant();
            movies = movies.Where(movie => movie.Title.ToLower().Contains(search));
        }

        var matches = await movies.OrderBy(movie => movie.Id).ToListAsync(cancellationToken);
        if (matches.Count == 0)
        {
            return TypedResults.NoContent();
        }
        return TypedResults.Ok(matches.Select(ToMovieDTO));
    }

    public static async Task<Results<NotFound, Ok<MovieDTO>>> GetMoviesById(
        BeetleMoviesContext context, int moviesId, CancellationToken cancellationToken)
    {
        var movie = await context.Movies.AsNoTracking()
            .SingleOrDefaultAsync(movie => movie.Id == moviesId, cancellationToken);
        if (movie == null)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.Ok(ToMovieDTO(movie));
    }

    public static async Task<CreatedAtRoute<MovieDTO>> CreateMoviesAsync(
        BeetleMoviesContext context, MovieForCreatingDTO request, CancellationToken cancellationToken)
    {
        var movie = new Movie { Title = request.Title.Trim(), Year = request.Year, Rating = request.Rating };
        context.Movies.Add(movie);
        await context.SaveChangesAsync(cancellationToken);

        return TypedResults.CreatedAtRoute(ToMovieDTO(movie), "GetMovies", new { moviesId = movie.Id });
    }

    public static async Task<Results<NotFound, Ok>> UpdateMoviesAsync(
        BeetleMoviesContext context, int moviesId, MovieForUpdatingDTO request, CancellationToken cancellationToken)
    {
        var title = request.Title.Trim();
        var updated = await context.Movies.Where(movie => movie.Id == moviesId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(movie => movie.Title, title)
                .SetProperty(movie => movie.Year, request.Year)
                .SetProperty(movie => movie.Rating, request.Rating), cancellationToken);

        if (updated == 0)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.Ok();
    }

    public static async Task<Results<NotFound, NoContent>> DeleteMoviesAsync(
        BeetleMoviesContext context, int moviesId, CancellationToken cancellationToken)
    {
        var deleted = await context.Movies.Where(movie => movie.Id == moviesId)
            .ExecuteDeleteAsync(cancellationToken);

        if (deleted == 0)
        {
            return TypedResults.NotFound();
        }
        return TypedResults.NoContent();
    }

    private static MovieDTO ToMovieDTO(Movie movie)
    {
        return new MovieDTO { Id = movie.Id, Title = movie.Title, Year = movie.Year, Rating = movie.Rating };
    }
}
