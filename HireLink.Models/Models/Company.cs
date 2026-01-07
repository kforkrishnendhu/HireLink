namespace HireLink.Models.Models
{
    public class Company
    {
        [Key]
        [ForeignKey("User")]
        public int CompanyId { get; set; }  
        [Required, StringLength(255)]
        public string CompanyName { get; set; }

        [Required, StringLength(255)]
        public string Industry { get; set; }

        [Url]
        public string Website { get; set; }

        [Required, StringLength(255)]
        public string Location { get; set; }

        [Required]
        public string CompanySize { get; set; }

        public string AboutCompany { get; set; }

        [Url]
        public string CompanyLogo { get; set; }

        [Url]
        public string BackgroundDp { get; set; }

        public List<string>? Images { get; set; } // JSON format

        public string WorkingDays { get; set; } 

        [Required, StringLength(20)]
        public string SubscriptionStatus { get; set; } // "Active", "Expired", "Pending"

        public int? SubscriptionPlanId { get; set; }

        [ForeignKey("SubscriptionPlanId")]
        public SubscriptionPlan SubscriptionPlan { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } // Navigation Property
    }
}