using AutoMapper;
using CleanArchApi.Application.ViewModels.User;
using CleanArchApi.Domain.Models;

namespace Ecommerce.Application.Mapper
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<UserViewModel, User>()
            .ForMember(dest => dest.Id, src => src.MapFrom(model => model.Id))
            .ForMember(dest => dest.FirstName, src => src.MapFrom(model => model.FirstName))
            .ForMember(dest => dest.Phone, src => src.MapFrom(model => model.Phone));

            CreateMap<User, UserViewModel>()
            .ForMember(dest => dest.Id, src => src.MapFrom(model => model.Id))
            .ForMember(dest => dest.FirstName, src => src.MapFrom(model => model.FirstName))
            .ForMember(dest => dest.Phone, src => src.MapFrom(model => model.Phone));

        }
        
    }

}