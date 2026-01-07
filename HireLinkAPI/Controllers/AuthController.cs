

namespace HireLinkAPI.Controllers
{
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IValidator<UserLoginDto> _validatorlogin;

        private readonly IValidator<UserRegisterDto> _validatorreg;

        public AuthController(IAuthService authService, IValidator<UserLoginDto> validatorlogin, IValidator<UserRegisterDto> validatorreg)
        {
            _authService = authService;
            _validatorlogin = validatorlogin;
            _validatorreg = validatorreg;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto userRegisterDto)
        {
            await _validatorreg.ValidateAndThrowAsync(userRegisterDto);

            await _authService.RegisterUserAsync(userRegisterDto);

            await _authService.GenerateAndSendOtpAsync(userRegisterDto.Email);

            return Ok(new { success = true, message = "Registration successful. OTP sent to email." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto userLoginDto)
        {
            var validationResult = await _validatorlogin.ValidateAsync(userLoginDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
            }

            var result = await _authService.LoginUserAsync(userLoginDto);

            return Ok(new { message = result.Message, accessToken = result.Token, refreshToken = result.RefreshToken });
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDTO refreshTokenRequestDTO)
        {
            if (refreshTokenRequestDTO == null || string.IsNullOrEmpty(refreshTokenRequestDTO.RefreshToken))
            {
                return BadRequest(new { message = "Invalid refresh token request." });
            }

            var tokenResponse = await _authService.RefreshTokenAsync(refreshTokenRequestDTO.RefreshToken);


            return Ok(new
            {
                accessToken = tokenResponse.Token,
                refreshToken = tokenResponse.RefreshToken,
                message = tokenResponse.Message
            });
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            var result = await _authService.SendPasswordResetEmailAsync(request.Email);

            return Ok(new { message = "Password reset email sent successfully" });
        }

        [HttpGet("verify-reset-token")]
        public async Task<IActionResult> VerifyResetToken([FromQuery] VerifyResetTokenDto request)
        {
            var isValid = await _authService.VerifyResetTokenAsync(request.Token);

            return Ok(isValid);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto request)
        {
            var resetSuccess = await _authService.ResetPasswordAsync(request.Token, request.NewPassword);

            return Ok(resetSuccess);
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] OtpVerificationDto request)
        {
            var result = await _authService.VerifyOtpAsync(request.Email, request.Otp);
            return Ok(result);
        }

        [HttpPost("resend-otp")]
        public async Task<IActionResult> ResendOtp([FromBody] ResendOtpDto resendOtpDto)
        {
            var result = await _authService.ResendOtpAsync(resendOtpDto.Email);
            return Ok(result);
        }

    }
}

