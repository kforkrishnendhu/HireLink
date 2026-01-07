using System;
using AutoMapper;

namespace HireLink.DataAccess.Repositories
{
	public class CompanyRepository : Repository<Company>, ICompanyRepository
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<UserRepository> _logger;

        public CompanyRepository(ApplicationDbContext context, IMemoryCache cache, ILogger<UserRepository> logger)
            : base(context) 
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<Company?> GetCompanyByIdAsync(int id)
        {
            string cacheKey = $"User_{id}";
            if (!_cache.TryGetValue(cacheKey, out Company? company))
            {
                _logger.LogInformation("Fetching company from DB: {CompanyId}", id);
                company = await _context.Companies.FirstOrDefaultAsync(u => u.CompanyId == id);

                if (company != null)
                {
                    _cache.Set(cacheKey, company, TimeSpan.FromMinutes(10)); 
                }
            }
            else
            {
                _logger.LogInformation("Company fetched from cache: {CompanyId}", id);
            }

            return company;
        }

       
    }
}

