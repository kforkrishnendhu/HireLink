using System;
namespace HireLink.Models.DTO
{
    public class JobSeekerProfileDto
    {
        public string? Bio { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? GitHubUrl { get; set; }
        public decimal? ExpectedSalary { get; set; }

        public List<ExperienceDto> Experiences { get; set; } = new();
        public List<EducationDto> Educations { get; set; } = new();
        public List<CertificationDto> Certifications { get; set; } = new();
        public List<PortfolioLinkDto> PortfolioLinks { get; set; } = new();
        public List<SkillDto> Skills { get; set; } = new();
        public List<ResumeDto> Resumes { get; set; } = new();
    }
}