
namespace HireLink.Models.Models
{
	public class User
	{
		[Key]
		public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(6)]
        public string PasswordHash { get; set; } 

        [Required, MaxLength(20)]
        public string Role { get; set; }  // e.g., "JobSeeker", "Company", "Admin"

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public string Status { get; set; } = "Active";

        public string? OtpCode { get; set; }     
        public DateTime? OtpExpiry { get; set; } 
        public bool IsVerified { get; set; } = false;

        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }

        public string? PasswordResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }
    }
}

