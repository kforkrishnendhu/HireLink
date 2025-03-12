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
            if (!result.Success)
                return Unauthorized(new { message = result.Message });

            return Ok(new { message = result.Message, token = result.Token });
        }

        //[HttpPost("send-otp")]
        //public async Task<IActionResult> SendOtp([FromBody] OtpRequestDto request)
        //{
        //    var result = await _authService.GenerateAndSendOtpAsync(request.Email);
        //    return Ok(result);
        //}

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

