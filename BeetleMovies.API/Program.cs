using BeetleMovies.API.DBContexts;
using BeetleMovies.API.Extensions;
using Microsoft.EntityFrameworkCore;

namespace BeetleMovies.API;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddDbContext<BeetleMoviesContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("BeetleMovieStr")));
        builder.Services.AddProblemDetails();
        builder.Services.AddOpenApi();
        builder.Services.AddValidation();
        builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

        var app = builder.Build();
        app.UseExceptionHandler();
        app.UseStatusCodePages();

        if (app.Environment.IsDevelopment())
        {
            await using var scope = app.Services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<BeetleMoviesContext>();
            await context.Database.MigrateAsync();
            app.MapOpenApi();
        }

        app.RegisterMoviesEndpoints();
        app.RegisterDirectorsEndpoints();
        await app.RunAsync();
    }
}
