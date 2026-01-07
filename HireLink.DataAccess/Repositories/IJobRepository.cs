using System;
namespace HireLink.DataAccess.Repositories
{
    public interface IJobRepository : IRepository<Job>
    {
        Task<Job?> GetJobByIdAsync(int id);
        Task<PaginatedResult<JobDto>> GetAllJobsAsync(int companyId, int page, int pageSize, string? search);

    }
}

