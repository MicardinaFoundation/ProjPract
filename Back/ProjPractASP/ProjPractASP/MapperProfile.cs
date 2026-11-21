using AutoMapper;
using ProjPractASP.Data;
using ProjPractASP.Model;

namespace ProjPractASP
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<VariantAddDto, Variant>();
            CreateMap<UserAddDto, User>();
            //CreateMap<VariantUserAddDto, VariantUser>();
        }
    }
}
