using System;
namespace HireLink.Models.DTO
{
	public class JobCreateDto
	{
        public int CompanyId { get; set; }

        public string JobTitle { get; set; } = string.Empty;
        public string JobDescription { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobType { get; set; } = string.Empty;  // Full-Time, Part-Time, etc.
        public string? SalaryRange { get; set; }
        public string Status { get; set; } = "Active";
        public DateTime? ExpiryDate { get; set; }
    }
}

