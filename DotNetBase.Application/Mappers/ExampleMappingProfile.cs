using AutoMapper;
using DotNetBase.Domain.Entities;
using DotNetBase.Domain.Models.Examples;

namespace DotNetBase.Application.Mappers
{
    public class ExampleMappingProfile : Profile
    {
        public ExampleMappingProfile()
        {
            CreateMap<Example, ExampleResponse>();

            CreateMap<CreateExampleRequest, Example>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore());

            CreateMap<UpdateExampleRequest, Example>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.UpdatedAt, o => o.Ignore());
        }
    }
}
