using System;
namespace HireLink.Models.Models
{
	public class Job
	{
        [Key]
        public int JobId { get; set; }

        [Required]
        [ForeignKey("Company")]
        public int CompanyId { get; set; }

        [Required, StringLength(255)]
        public string JobTitle { get; set; }

        [Required]
        public string JobDescription { get; set; }

        [Required]
        public string Requirements { get; set; } 

        [Required, StringLength(255)]
        public string Location { get; set; }

        [Required, StringLength(50)]
        public string JobType { get; set; } // Full-Time, Part-Time, Contract, Internship, Remote

        [StringLength(100)]
        public string SalaryRange { get; set; } 

        [Required, StringLength(50)]
        public string Status { get; set; } = "Pending"; // Open, Closed

        public DateTime? ExpiryDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Company Company { get; set; }
    }
}

