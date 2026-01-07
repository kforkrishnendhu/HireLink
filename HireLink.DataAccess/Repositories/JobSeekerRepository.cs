using System;
namespace HireLink.DataAccess.Repositories
{
    public class JobSeekerRepository : Repository<JobSeeker>, IJobSeekerRepository
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<JobSeekerRepository> _logger;

        public JobSeekerRepository(ApplicationDbContext context, IMemoryCache cache, ILogger<JobSeekerRepository> logger)
            : base(context)
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<JobSeeker?> GetJobSeekerByIdAsync(int id)
        {
            string cacheKey = $"JobSeeker_Full_{id}";

            if (!_cache.TryGetValue(cacheKey, out JobSeeker? jobSeeker))
            {
                _logger.LogInformation("Fetching JobSeeker full profile from DB: {Id}", id);

                jobSeeker = await _context.JobSeekers
                    .Include(js => js.Experiences)
                    .Include(js => js.Educations)
                    .Include(js => js.Certifications)
                    .Include(js => js.PortfolioLinks)
                    .Include(js => js.Skills)
                    .Include(js => js.Resumes)
                    .FirstOrDefaultAsync(js => js.JobSeekerId == id);

                if (jobSeeker != null)
                {
                    _cache.Set(cacheKey, jobSeeker, TimeSpan.FromMinutes(10));
                }
            }
            else
            {
                _logger.LogInformation("JobSeeker full profile fetched from cache: {Id}", id);
            }

            return jobSeeker;
        }
    }
}
