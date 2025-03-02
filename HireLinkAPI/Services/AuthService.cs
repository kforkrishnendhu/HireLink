using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HireLink.DataAccess.Repositories;
using HireLink.Models.DTO;
using HireLink.Models.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using static System.Net.WebRequestMethods;
 
namespace HireLinkAPI.Services
{
	public class AuthService : IAuthService
	{
		private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly ILogger<AuthService> _logger;
        private readonly IDistributedCache _cache;

        public AuthService(IUserRepository userRepository,
            IPasswordHasher<User> passwordHasher,
            IConfiguration configuration,
            IEmailService emailService,
            ILogger<AuthService> logger,
            IDistributedCache cache)
		{
			_userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
            _emailService = emailService;
            _logger = logger;
            _cache = cache;
        }

        public async Task<LoginResultDto> LoginUserAsync(UserLoginDto userLoginDto)
        {
            _logger.LogInformation("User login attempt: {Email}", userLoginDto.Email);

            ///////in memory caching
            ///
            //string cacheKey = $"User_{userLoginDto.Email}";
            //if (!_cache.TryGetValue(cacheKey, out User? user))
            //{
            //    _logger.LogInformation("Fetching user from DB: {Email}", userLoginDto.Email);
            //    user = await _userRepository.GetUserByEmailAsync(userLoginDto.Email);

            //    if (user != null)
            //    {
            //        _cache.Set(cacheKey, user, TimeSpan.FromMinutes(10)); // Store in cache for 10 minutes
            //    }
            //}
            //else
            //{
            //    _logger.LogInformation("User fetched from cache: {Email}", userLoginDto.Email);
            //}

            /////////Redis caching

            string cacheKey = $"User_{userLoginDto.Email}";
            string? cachedUser = await _cache.GetStringAsync(cacheKey);
            User? user;

            if (!string.IsNullOrEmpty(cachedUser))
            {
                _logger.LogInformation("User fetched from Redis cache: {Email}", userLoginDto.Email);
                user = JsonConvert.DeserializeObject<User>(cachedUser);
            }
            else
            {
                _logger.LogInformation("Fetching user from DB: {Email}", userLoginDto.Email);
                user = await _userRepository.GetUserByEmailAsync(userLoginDto.Email);

                if (user != null)
                {
                    await _cache.SetStringAsync(cacheKey, JsonConvert.SerializeObject(user),
                        new DistributedCacheEntryOptions
                        {
                            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
                        });
                }
            }

            if (user == null)
            {
                _logger.LogWarning("User not found: {Email}", userLoginDto.Email);
                return new LoginResultDto { Success = false, Message = "User not found." };
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash!, userLoginDto.Password);
            if (result != PasswordVerificationResult.Success)
            {
                _logger.LogWarning("Invalid password attempt for: {Email}", userLoginDto.Email);
                return new LoginResultDto { Success = false, Message = "Invalid credentials." };
            }

            // Generate token
            var token = GenerateJwtToken(user);

            _logger.LogInformation("User {Email} logged in successfully", userLoginDto.Email);
            return new LoginResultDto
            {
                Success = true,
                Message = "Login successful.",
                Token = token
            };
        }


        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(ClaimTypes.Email, user.Email!),
            new Claim(ClaimTypes.Role, user.Role ?? "JobSeeker"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(Convert.ToDouble(jwtSettings["ExpiryMinutes"] ?? "60")),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<string> RegisterUserAsync(UserRegisterDto userRegisterDto)
        {
            if(await _userRepository.UserExistsAsync(userRegisterDto.Email))
            {
                return "User already exists..";
            }
            var user = new User
            {
                FullName = userRegisterDto.FullName,
                Email = userRegisterDto.Email,
                PasswordHash = _passwordHasher.HashPassword(null!, userRegisterDto.Password),
                Role = userRegisterDto.Role
            };
            await _userRepository.AddUserAsync(user);

            // Remove outdated cache
            _cache.Remove("AllUsers");

            return "User registered successfully.";
        }

        public async Task<OtpResponseDto> GenerateAndSendOtpAsync(string email)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null)
                return new OtpResponseDto { Success = false, Message = "User not found." };

            // Generate a 6-digit OTP
            var otp = new Random().Next(100000, 999999).ToString();
            user.OtpCode = otp;
            user.OtpExpiry = DateTime.UtcNow.AddMinutes(5);
            await _userRepository.UpdateUserAsync(user);

            await _emailService.SendEmailAsync(email, "Your OTP Code", $"Your OTP is: {otp}");


            return new OtpResponseDto { Success = true, Message = "OTP sent successfully." };
        }

        public async Task<OtpResponseDto> ResendOtpAsync(string email)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null)
                return new OtpResponseDto { Success = false, Message = "User not found." };

            // Generate new OTP and set expiry
            var newOtp = new Random().Next(100000, 999999).ToString();
            user.OtpCode = newOtp;
            user.OtpExpiry = DateTime.Now.AddMinutes(5); // OTP valid for 5 minutes

            await _userRepository.UpdateUserAsync(user);

            await _emailService.SendEmailAsync(email, "Your OTP Code", $"Your OTP is: {newOtp}");


            return new OtpResponseDto { Success = true, Message = "A new OTP has been sent to your email." };
        }

        public async Task<OtpResponseDto> VerifyOtpAsync(string email, string otp)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null)
                return new OtpResponseDto { Success = false, Message = "User not found." };

            if (user.OtpCode != otp || user.OtpExpiry < DateTime.UtcNow)
                return new OtpResponseDto { Success = false, Message = "Invalid or expired OTP." };

            // Mark user as verified and clear OTP
            user.IsVerified = true;
            user.OtpCode = null;
            user.OtpExpiry = null;
            await _userRepository.UpdateUserAsync(user);

            return new OtpResponseDto { Success = true, Message = "OTP verified successfully." };
        }


    }
}

