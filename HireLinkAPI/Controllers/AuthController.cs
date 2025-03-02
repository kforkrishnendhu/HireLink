using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HireLink.Models.DTO;
using HireLinkAPI.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
 
namespace HireLinkAPI.Controllers
{
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        } 

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto userRegisterDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Invalid input data." });

            var result = await _authService.RegisterUserAsync(userRegisterDto);
            if (result == null)
                return BadRequest(new { success = false, message = "Failed to register user." });

            if (result == "User already exists..")
                return BadRequest(new { success = false, message = "User already exists.." });

            return Ok(new { success = true, message = result });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto userLoginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.LoginUserAsync(userLoginDto);
            if (!result.Success)
                return Unauthorized(new { message = result.Message });

            return Ok(new { message = result.Message, token = result.Token });
        }

        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] OtpRequestDto request)
        {
            var result = await _authService.GenerateAndSendOtpAsync(request.Email);
            return Ok(result);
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

