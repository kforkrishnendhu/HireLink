using System;
namespace HireLink.Models.Models
{
    public class JobSeeker
    {
        [Key]
        [ForeignKey("User")]
        public int JobSeekerId { get; set; }
        public User User { get; set; }

        public string Bio { get; set; }

        [Url]
        public string LinkedInUrl { get; set; }

        [Url]
        public string GitHubUrl { get; set; }

        public string SalaryRange { get; set; }

        public ICollection<Experience> Experiences { get; set; } = new List<Experience>();
        public ICollection<Education> Educations { get; set; } = new List<Education>();
        public ICollection<Certification> Certifications { get; set; } = new List<Certification>();
        public ICollection<PortfolioLink> PortfolioLinks { get; set; } = new List<PortfolioLink>();
        public ICollection<Skill> Skills { get; set; } = new List<Skill>();
        public ICollection<Resume> Resumes { get; set; } = new List<Resume>();
    }
}

