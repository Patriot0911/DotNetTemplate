using AutoMapper;
using DotNetBase.Domain.Entities.Auth;
using DotNetBase.Domain.Models.Auth;

namespace DotNetBase.Application.Mappers
{
    public class AuthMappingProfile : Profile
    {
        public AuthMappingProfile()
        {
            CreateMap<User, UserResponse>();
        }
    }
}
