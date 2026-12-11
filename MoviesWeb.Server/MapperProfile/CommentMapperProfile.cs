using AutoMapper;
using MoviesWeb.Server.Contracts.Comment;
using Services.DTOs.Comments;

namespace MoviesWeb.Server.MapperProfile
{
    public class CommentMapperProfile : Profile
    {
        public CommentMapperProfile()
        {
            CreateMap<AddCommentContract, CommentCreateDTO>().ReverseMap();
        }
    }
}
