using AutoMapper;
using MS_Example.Models;
using MS_Example_Infra.Models;

namespace MS_Example.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, dBProduct>().ReverseMap();
        }
    }
}
