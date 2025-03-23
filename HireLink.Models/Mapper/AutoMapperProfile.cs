
namespace HireLink.Models.Mapper
{
	public class AutoMapperProfile:Profile
	{
        public AutoMapperProfile()
        {
            CreateMap<User, LoginResultDto>();
            CreateMap<User, JobSeekerDto>().ReverseMap();
            CreateMap<User, CompanyDto>().ReverseMap();
        }
    }
}

