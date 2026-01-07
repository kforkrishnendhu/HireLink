using System;
namespace HireLinkAPI.Services
{
	public interface IJobService
	{
        Task<PaginatedResult<JobDto>> GetAllJobsAsync(int companyId, int page, int pageSize, string? search);
        Task<JobDto?> GetJobByIdAsync(int id);
        Task<bool> DeleteJobAsync(int jobId);
        Task<JobDto?> CreateJobAsync(JobCreateDto dto);
    }
}

