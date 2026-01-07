using System.Security.Cryptography;

namespace HireLinkAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IJobSeekerRepository _jobSeekerRepository;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly ILogger<AuthService> _logger;
        private readonly IDistributedCache _cache;
        private readonly IMapper _mapper; // Add AutoMapper

        public AuthService(IUserRepository userRepository,
            ICompanyRepository companyRepository,
            IJobSeekerRepository jobSeekerRepository,
            IPasswordHasher<User> passwordHasher,
            IConfiguration configuration,
            IEmailService emailService,
            ILogger<AuthService> logger,
            IDistributedCache cache,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _companyRepository = companyRepository;
            _jobSeekerRepository = jobSeekerRepository;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
            _emailService = emailService;
            _logger = logger;
            _cache = cache;
            _mapper = mapper;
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
                throw new NotFoundException("User not found");
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash!, userLoginDto.Password);
            if (result != PasswordVerificationResult.Success)
            {
                _logger.LogWarning("Invalid password attempt for: {Email}", userLoginDto.Email);
                throw new UnauthorizedException("Invalid credentials");
            }

            // Generate token
            //var token = GenerateJwtToken(user);
            var accessToken = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _userRepository.UpdateAsync(user);

            _logger.LogInformation("User {Email} logged in successfully", userLoginDto.Email);

            // Use AutoMapper to map User to LoginResultDto
            var loginResult = _mapper.Map<LoginResultDto>(user);
            loginResult.Success = true;
            loginResult.Message = "Login successful.";
            loginResult.Token = accessToken;
            loginResult.RefreshToken = refreshToken;

            return loginResult;


        }

        public async Task<LoginResultDto> RefreshTokenAsync(string refreshToken)
        {
            var user = await _userRepository.GetUserByRefreshTokenAsync(refreshToken);

            if (user == null)
            {
                throw new UnauthorizedException("Invalid or expired refresh token.");
            }

            if (user.RefreshToken != refreshToken || user.RefreshTokenExpiry < DateTime.UtcNow)
            {
                throw new UnauthorizedException("Invalid or expired refresh token.");
            }

            var newAccessToken = GenerateJwtToken(user);
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _userRepository.UpdateAsync(user);

            return new LoginResultDto
            {
                Token = newAccessToken,
                RefreshToken = newRefreshToken,
                Message = "Token refreshed successfully."
            };
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var keyValue = jwtSettings["Key"];
            if (string.IsNullOrWhiteSpace(keyValue))
                throw new Exception("JWT Key is not configured.");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyValue));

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
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpiryMinutes"] ?? "60")),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }
            return Convert.ToBase64String(randomNumber);
        }

        //private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        //{
        //    var jwtSettings = _configuration.GetSection("JwtSettings");
        //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

        //    var tokenValidationParameters = new TokenValidationParameters
        //    {
        //        ValidateIssuer = true,
        //        ValidateAudience = true,
        //        ValidateIssuerSigningKey = true,
        //        IssuerSigningKey = key,
        //        ValidateLifetime = false,
        //        ValidIssuer = jwtSettings["Issuer"],
        //        ValidAudience = jwtSettings["Audience"]
        //    };

        //    var tokenHandler = new JwtSecurityTokenHandler();
        //    var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);

        //    if (securityToken is not JwtSecurityToken jwtSecurityToken ||
        //        !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        //    {
        //        return null;
        //    }

        //    return principal;
        //}

        public async Task<string> RegisterUserAsync(UserRegisterDto userRegisterDto)
        {
            if (await _userRepository.UserExistsAsync(userRegisterDto.Email))
            {
                throw new BadRequestException("User already exists");
            }
            try
            {
                await _userRepository.BeginTransactionAsync();

                var user = new User
                {
                    FullName = userRegisterDto.FullName,
                    Email = userRegisterDto.Email,
                    PasswordHash = _passwordHasher.HashPassword(null!, userRegisterDto.Password),
                    Role = userRegisterDto.Role
                };
                await _userRepository.AddAsync(user);

                Console.WriteLine("User added with ID: " + user.UserId);
                if (user.UserId <= 0)
                    throw new Exception("UserId not generated");

                if (userRegisterDto.Role == "Company")
                {
                    var company = new Company
                    {
                        CompanyId = user.UserId,
                        CompanyName = " ",
                        Industry = " ",
                        Website = " ",
                        Location = " ",
                        CompanySize = " ",
                        AboutCompany = "",
                        CompanyLogo = "",
                        BackgroundDp = " ",
                        Images = new List<string>(),
                        WorkingDays = " ",
                        SubscriptionStatus = " ",
                        SubscriptionPlanId = null,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    await _companyRepository.AddAsync(company);
                }
                else if (userRegisterDto.Role == "JobSeeker")
                {
                    var jobSeeker = new JobSeeker
                    {
                        JobSeekerId = user.UserId,
                        Bio = "",
                        GitHubUrl = "",
                        LinkedInUrl = "",
                        SalaryRange = ""
                    };
                    await _jobSeekerRepository.AddAsync(jobSeeker);
                }

                await _userRepository.CommitTransactionAsync();


                _cache.Remove("AllUsers");

                return "User registered successfully.";
            }
            catch
            {
                await _userRepository.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<bool> SendPasswordResetEmailAsync(string email)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null) return false; // User not found

            // Generate Token
            var token = GenerateResetToken(user.UserId);

            // Store Token in Database
            user.PasswordResetToken = token;
            user.ResetTokenExpiry = DateTime.UtcNow.AddHours(1); // Token expires in 1 hour
            await _userRepository.UpdateAsync(user);

            // Construct Reset Link
            var frontendUrl = _configuration["FrontendUrl"]; // Example: "https://yourapp.com"
            var resetLink = $"{frontendUrl}/reset-password?token={token}";

            // Send Email
            var subject = "Password Reset Request";
            var body = $"Click the link to reset your password: <a href='{resetLink}'>Reset Password</a>";
            await _emailService.SendEmailAsync(user.Email, subject, body);

            return true;
        }

        private string GenerateResetToken(int userId)
        {
            var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"]!);
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim("userId", userId.ToString()) }),
                Expires = DateTime.UtcNow.AddHours(1), // 1-hour expiry
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<bool> VerifyResetTokenAsync(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"]!);

            try
            {
                var parameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateLifetime = true
                };

                var principal = tokenHandler.ValidateToken(token, parameters, out var validatedToken);
                var userIdClaim = principal.FindFirst("userId");

                if (userIdClaim == null)
                    return false;

                var userId = int.Parse(userIdClaim.Value);
                var user = await _userRepository.GetUserByIdAsync(userId);

                if (user == null || user.PasswordResetToken != token || user.ResetTokenExpiry < DateTime.UtcNow)
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"]!);

            try
            {
                var parameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateLifetime = true
                };

                var principal = tokenHandler.ValidateToken(token, parameters, out var validatedToken);
                var userIdClaim = principal.FindFirst("userId");

                if (userIdClaim == null)
                    return false;

                var userId = int.Parse(userIdClaim.Value);
                var user = await _userRepository.GetUserByIdAsync(userId);

                if (user == null || user.PasswordResetToken != token || user.ResetTokenExpiry < DateTime.UtcNow)
                    return false;

                user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
                user.PasswordResetToken = null;
                user.ResetTokenExpiry = null;
                await _userRepository.UpdateAsync(user);

                return true;
            }
            catch
            {
                return false;
            }
        }


        public async Task<OtpResponseDto> GenerateAndSendOtpAsync(string email)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null)
                throw new NotFoundException("User not found.");

            // Generate a 6-digit OTP
            var otp = new Random().Next(100000, 999999).ToString();
            user.OtpCode = otp;
            user.OtpExpiry = DateTime.UtcNow.AddMinutes(5);
            await _userRepository.UpdateAsync(user);

            try
            {
                await _emailService.SendEmailAsync(email, "Your OTP Code", $"Your OTP is: {otp}");
                return new OtpResponseDto { Success = true, Message = "OTP sent successfully." };
            }
            catch (Exception ex)
            {
                user.OtpCode = null;
                user.OtpExpiry = null;
                await _userRepository.UpdateAsync(user);

                throw new EmailSendException("Failed to send OTP email.", ex);
            }

        }

        public async Task<OtpResponseDto> ResendOtpAsync(string email)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null)
                throw new NotFoundException("User not found.");

            // Generate new OTP and set expiry
            var newOtp = new Random().Next(100000, 999999).ToString();
            user.OtpCode = newOtp;
            user.OtpExpiry = DateTime.Now.AddMinutes(5);

            await _userRepository.UpdateAsync(user);

            try
            {
                await _emailService.SendEmailAsync(
                    email,
                    "Your OTP Code",
                    $"Your OTP is: {newOtp}"
                );

                return new OtpResponseDto
                {
                    Success = true,
                    Message = "A new OTP has been sent to your email."
                };
            }
            catch (Exception ex)
            {
                user.OtpCode = null;
                user.OtpExpiry = null;
                await _userRepository.UpdateAsync(user);

                throw new EmailSendException("Failed to resend OTP email.", ex);
            }
        }

        public async Task<OtpResponseDto> VerifyOtpAsync(string email, string otp)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null)
                throw new NotFoundException("User not found.");

            if (user.OtpCode == null || user.OtpExpiry == null)
                throw new BadRequestException("OTP not generated.");

            if (user.OtpExpiry < DateTime.UtcNow)
                throw new BadRequestException("OTP has expired.");

            if (user.OtpCode != otp)
                throw new UnauthorizedException("Invalid OTP.");

            user.IsVerified = true;
            user.OtpCode = null;
            user.OtpExpiry = null;
            await _userRepository.UpdateAsync(user);

            return new OtpResponseDto { Success = true, Message = "OTP verified successfully." };
        }


    }
}

