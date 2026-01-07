using System;
namespace HireLink.Models.DTO
{
    public class ResumeDto
    {
        public int? ResumeId { get; set; }
        public string ResumeFile { get; set; }
        public string? GeneratedResumeJson { get; set; }
    }
}