using System;
using Microsoft.EntityFrameworkCore;

namespace HireLink.DataAccess.Repositories
{
    public class JobRepository : Repository<Job>, IJobRepository
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<JobRepository> _logger;

        public JobRepository(ApplicationDbContext context, IMemoryCache cache, ILogger<JobRepository> logger)
            : base(context)
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<PaginatedResult<JobDto>> GetAllJobsAsync(int companyId, int page, int pageSize, string? search)
        {
            var query = _context.Jobs
                .Include(j => j.Company)
                .Where(j => j.CompanyId == companyId &&
                       (string.IsNullOrEmpty(search) || j.JobTitle.Contains(search)));

            int totalCount = await query.CountAsync();

            var jobs = await query
                .OrderByDescending(j => j.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(j => new JobDto
                {
                    JobId = j.JobId,
                    CompanyId = j.CompanyId,
                    JobTitle = j.JobTitle,
                    JobDescription = j.JobDescription,
                    Requirements = j.Requirements,
                    Location = j.Location,
                    JobType = j.JobType,
                    SalaryRange = j.SalaryRange,
                    Status = j.Status,
                    ExpiryDate = j.ExpiryDate,
                    CreatedAt = j.CreatedAt,
                    UpdatedAt = j.UpdatedAt
                })
                .ToListAsync();

            return new PaginatedResult<JobDto>
            {
                Items = jobs,
                TotalCount = totalCount
            };
        }

        public async Task<Job?> GetJobByIdAsync(int id)
        {
            return await _context.Jobs
                .Include(j => j.Company)
                .FirstOrDefaultAsync(j => j.JobId == id);
        }

    }
}

