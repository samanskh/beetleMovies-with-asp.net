using BeetleMovies.API.DBContexts;
using BeetleMovies.API.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeetleMovies.API.EndpointHandlers;

public static class DirectorsHandlers
{
    public static async Task<Results<NotFound, Ok<List<DirectorDTO>>>> GetDirectorsAsync(
        BeetleMoviesContext context, int moviesId, CancellationToken cancellationToken)
    {
        var movie = await context.Movies.AsNoTracking().Include(movie => movie.Directors)
            .SingleOrDefaultAsync(movie => movie.Id == moviesId, cancellationToken);

        if (movie == null)
        {
            return TypedResults.NotFound();
        }

        var directors = movie.Directors.OrderBy(director => director.Id)
            .Select(director => new DirectorDTO
            {
                Id = director.Id,
                Name = director.Name,
                MovieId = movie.Id
            }).ToList();
        return TypedResults.Ok(directors);
    }

    public static async Task<Results<NotFound, NoContent>> AddDirectorAsync(
        BeetleMoviesContext context, int moviesId, DirectorForLinkingDTO request,
        CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        var movie = await context.Movies.Include(movie => movie.Directors)
            .SingleOrDefaultAsync(movie => movie.Id == moviesId, cancellationToken);
        if (movie == null)
        {
            return TypedResults.NotFound();
        }

        if (!movie.Directors.Any(director => director.Id == request.DirectorId))
        {
            var director = await context.Directors
                .SingleOrDefaultAsync(director => director.Id == request.DirectorId, cancellationToken);
            if (director == null)
            {
                return TypedResults.NotFound();
            }
            movie.Directors.Add(director);
            await context.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return TypedResults.NoContent();
    }
}
