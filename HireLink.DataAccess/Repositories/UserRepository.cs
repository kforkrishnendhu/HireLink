using System;
using HireLink.DataAccess.Data;
using HireLink.Models.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace HireLink.DataAccess.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(ApplicationDbContext context, IMemoryCache cache, ILogger<UserRepository> logger)
        {
            _context = context;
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

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UserExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}

