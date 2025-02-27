using System;
using HireLink.Models.DTO;

namespace HireLinkAPI.Services
{
	public interface IAuthService
	{
		Task<string> RegisterUserAsync(UserRegisterDto userRegisterDto);
		Task<LoginResultDto> LoginUserAsync(UserLoginDto userLoginDto);
        Task<OtpResponseDto> GenerateAndSendOtpAsync(string email);
        Task<OtpResponseDto> VerifyOtpAsync(string email, string otp);
        Task<OtpResponseDto> ResendOtpAsync(string email);

    }
} 

