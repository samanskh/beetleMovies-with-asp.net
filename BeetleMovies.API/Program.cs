using System.Net;
using AutoMapper;
using BeetleMovies.API.DBContexts;
using BeetleMovies.API.DTOs;
using BeetleMovies.API.EndpointHandlers;
using BeetleMovies.API.Entities;
using BeetleMovies.API.Extensions;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeetleMovies.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<BeetleMoviesContext>(
                o => o.UseSqlite(builder.Configuration["ConnectionStrings:BeetleMovieStr"])
            );

            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            builder.Services.AddProblemDetails();
            
            var app = builder.Build();

            if(!app.Environment.IsDevelopment()){
            app.UseExceptionHandler(configureaplicationBuilder =>
            {
                configureaplicationBuilder.Run(async context =>
                {
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    context.Response.ContentType = "text/html";
                    await context.Response.WriteAsync("An unexpected problem happened.");
                }
            );
            });
            }

            app.RegisterMoviesEndpoints();
            app.RegisterDirectorsEndpoints();
        
            

            app.Run();
        }
    }

}
