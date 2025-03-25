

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
            var validationResult = await _validatorreg.ValidateAsync(userRegisterDto);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
            }
           
            var result = await _authService.RegisterUserAsync(userRegisterDto);
            if (result == null)
                return BadRequest(new { success = false, message = "Failed to register user." });

            if (result == "User already exists..")
                return BadRequest(new { success = false, message = "User already exists.." });

            // Call OTP Generation & Sending after successful registration
            var otpSent = await _authService.GenerateAndSendOtpAsync(userRegisterDto.Email);
            if (!otpSent.Success)
                return BadRequest(new { success = false, message = "Failed to send OTP. Please try again." });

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

            if (result == null)
                return Unauthorized(new { message = "Invalid credentials." });

            if (!result.Success)
                return Unauthorized(new { message = result.Message });

            return Ok(new { message = result.Message, accessToken = result.Token , refreshToken=result.RefreshToken});
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDTO refreshTokenRequestDTO)
        {
            if (refreshTokenRequestDTO == null || string.IsNullOrEmpty(refreshTokenRequestDTO.RefreshToken))
            {
                return BadRequest(new { message = "Invalid refresh token request." });
            }

            var tokenResponse = await _authService.RefreshTokenAsync(refreshTokenRequestDTO.RefreshToken);

            if (tokenResponse == null)
            {
                return Unauthorized(new { message = "Invalid or expired refresh token." });
            }

            return Ok(tokenResponse);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            var result = await _authService.SendPasswordResetEmailAsync(request.Email);
            if (!result) return BadRequest(new { message = "User not found" });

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

