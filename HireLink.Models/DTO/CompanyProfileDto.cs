using System;
namespace HireLink.Models.DTO
{
    public class CompanyProfileDto
    {
        public int CompanyId { get; set; }

        public string CompanyName { get; set; }

        public string Industry { get; set; }

        public string? Website { get; set; }

        public string Location { get; set; }

        public string CompanySize { get; set; }

        public string? AboutCompany { get; set; }

        public string? CompanyLogo { get; set; }

        public string? BackgroundDp { get; set; }

        public List<string>? Images { get; set; }

        public string? WorkingDays { get; set; }

        public string SubscriptionStatus { get; set; }

        public int? SubscriptionPlanId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsProfileCompleted { get; set; }

    }
}

