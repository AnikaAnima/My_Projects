using FE55332Api.Data.Entities;
using AutoMapper;

namespace FE55332Api.DTOs
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            CreateMap<Property, PropertyDTO>();
            CreateMap<PropertyDTO, Property>();
            CreateMap<LeaseContract, LeaseDTO>();
        }
            
    }
}
