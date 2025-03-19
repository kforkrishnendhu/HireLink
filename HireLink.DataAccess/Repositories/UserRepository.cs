
namespace HireLink.DataAccess.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        //private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(ApplicationDbContext context, IMemoryCache cache, ILogger<UserRepository> logger)
            : base(context)  // Calls the base Repository<T> constructor
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            string cacheKey = $"User_{email}";
            if (!_cache.TryGetValue(cacheKey, out User? user))
            {
                _logger.LogInformation("Fetching user from DB: {Email}", email);
                user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

                if (user != null)
                {
                    _cache.Set(cacheKey, user, TimeSpan.FromMinutes(10)); // Cache for 10 minutes
                }
            }
            else
            {
                _logger.LogInformation("User fetched from cache: {Email}", email);
            }

            return user;
        }

        public async Task<User?> GetUserByRefreshTokenAsync(string refreshToken)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);
        }

        public async Task<bool> UserExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        // Job Seeker Management
        public async Task<IEnumerable<JobSeekerDto>> GetAllJobSeekersAsync()
        {
            return await _context.Users
                .Where(u => u.Role == "JobSeeker")
                .Select(u => new JobSeekerDto
                    {
                        UserId = u.UserId,
                        FullName = u.FullName,
                        Email = u.Email
                    })
                    .ToListAsync();
        }

        public async Task<User?> GetJobSeekerByIdAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == id && u.Role == "JobSeeker");
        }

        // Company Management
        public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync()
        {
            return await _context.Users
                .Where(u => u.Role == "Company")
                .Select(u => new CompanyDto
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email
                })
                    .ToListAsync();
        }

        public async Task<User?> GetCompanyByIdAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == id && u.Role == "Company");
        }
    }
}

