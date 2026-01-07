
namespace HireLink.Models.Mapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<User, LoginResultDto>();
            CreateMap<User, JobSeekerDto>().ReverseMap();
            CreateMap<User, CompanyDto>().ReverseMap();
            CreateMap<Company, CompanyProfileDto>();

            CreateMap<CompanyProfileDto, Company>()
                .ForMember(dest => dest.CompanyId, opt => opt.Ignore())
                .ForMember(dest => dest.SubscriptionStatus, opt => opt.Ignore());

            CreateMap<JobSeeker, JobSeekerProfileDto>()
                .ForMember(dest => dest.Experiences, opt => opt.MapFrom(src => src.Experiences))
                .ForMember(dest => dest.Educations, opt => opt.MapFrom(src => src.Educations))
                .ForMember(dest => dest.Certifications, opt => opt.MapFrom(src => src.Certifications))
                .ForMember(dest => dest.PortfolioLinks, opt => opt.MapFrom(src => src.PortfolioLinks))
                .ForMember(dest => dest.Skills, opt => opt.MapFrom(src => src.Skills))
                .ForMember(dest => dest.Resumes, opt => opt.MapFrom(src => src.Resumes));


            CreateMap<JobSeekerProfileDto, JobSeeker>()
                .ForMember(dest => dest.JobSeekerId, opt => opt.Ignore());

            CreateMap<Experience, ExperienceDto>().ReverseMap();
            CreateMap<Education, EducationDto>().ReverseMap();
            CreateMap<Certification, CertificationDto>().ReverseMap();
            CreateMap<PortfolioLink, PortfolioLinkDto>().ReverseMap();
            CreateMap<Skill, SkillDto>().ReverseMap();
            CreateMap<Resume, ResumeDto>().ReverseMap();
        }
    }
}

