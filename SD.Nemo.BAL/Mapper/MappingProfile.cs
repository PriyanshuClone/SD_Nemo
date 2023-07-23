using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.BAL.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegistrationRequestDto, TblEmployee>()
                .ForMember(u => u.UserName, opt => opt.MapFrom(x => x.Email));
        }
    }
}
