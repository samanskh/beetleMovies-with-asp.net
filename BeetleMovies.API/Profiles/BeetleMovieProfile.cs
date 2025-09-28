using System;
using AutoMapper;
using BeetleMovies.API.Entities;
using BeetleMovies.API.DTOs;

namespace BeetleMovies.API.Profiles;

public class BeetleMovieProfile : Profile
{
    public BeetleMovieProfile()
    { 
        CreateMap<Movie,MovieDTO>().ReverseMap();
        CreateMap<Movie,MovieForCreatingDTO>().ReverseMap();
        CreateMap<Movie,MovieForUpdatingDTO>().ReverseMap();
        CreateMap<Director,DirectorDTO>()
            .ForMember(x => x.MovieId, o => o.MapFrom(d => d.Movies.First().Id));


    }
}
