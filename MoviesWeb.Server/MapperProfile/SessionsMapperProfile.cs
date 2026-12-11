using AutoMapper;
using MoviesWeb.Server.Contracts.Session;
using Services.DTOs.MovieSession;

namespace MoviesWeb.Server.MapperProfile
{
    public class SessionsMapperProfile : Profile
    {
        public SessionsMapperProfile()
        {
            CreateMap<SessionCreateContract, SessionCreateDTO>().ReverseMap();
            CreateMap<SessionUpdateContract, SessionUpdateDTO>().ReverseMap();
            CreateMap<SessionParamsContract, SessionParamsDTO>().ReverseMap();
        }
    }
}
