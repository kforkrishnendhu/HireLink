
namespace HireLinkAPI.Services
{
	public interface IAuthService
	{
		Task<string> RegisterUserAsync(UserRegisterDto userRegisterDto);
		Task<LoginResultDto> LoginUserAsync(UserLoginDto userLoginDto);
        Task<OtpResponseDto> GenerateAndSendOtpAsync(string email);
        Task<OtpResponseDto> VerifyOtpAsync(string email, string otp);
        Task<OtpResponseDto> ResendOtpAsync(string email);
        Task<LoginResultDto> RefreshTokenAsync(string refreshToken);
        Task<bool> SendPasswordResetEmailAsync(string email);
        Task<bool> VerifyResetTokenAsync(string token);
        Task<bool> ResetPasswordAsync(string token, string newPassword);
    }
} 

