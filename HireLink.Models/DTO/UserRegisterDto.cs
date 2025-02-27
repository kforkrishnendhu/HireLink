using System;
namespace HireLink.Models.DTO
{
	public class UserRegisterDto
	{
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string Role { get; set; } = "JobSeeker";  // Default role
    }  
}

