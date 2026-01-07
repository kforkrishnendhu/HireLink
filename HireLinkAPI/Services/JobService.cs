using System;
namespace HireLinkAPI.Services
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepository;
        private readonly IMapper _mapper; // AutoMapper instance

        public JobService(IJobRepository jobRepository, IMapper mapper)
        {
            _jobRepository = jobRepository;
            _mapper = mapper;
        }

        //jobseeker mngmnt
        public async Task<PaginatedResult<JobDto>> GetAllJobsAsync(int companyId, int page, int pageSize, string? search)
        {
            var paginatedJobs = await _jobRepository.GetAllJobsAsync(companyId, page, pageSize, search);

            return new PaginatedResult<JobDto>
            {
                Items = _mapper.Map<List<JobDto>>(paginatedJobs.Items),
                TotalCount = paginatedJobs.TotalCount
            };


        }

        public async Task<JobDto?> GetJobByIdAsync(int id)
        {
            var job = await _jobRepository.GetJobByIdAsync(id);
            return job == null ? null : _mapper.Map<JobDto>(job);
        }

        public async Task<bool> DeleteJobAsync(int jobId)
        {
            var job = await _jobRepository.GetJobByIdAsync(jobId);
            if (job == null) return false;

            await _jobRepository.DeleteAsync(job);
            return true;
        }

        public async Task<JobDto?> CreateJobAsync(JobCreateDto dto)
        {
            var job = new Job
            {
                CompanyId = dto.CompanyId,
                JobTitle = dto.JobTitle,
                JobDescription = dto.JobDescription,
                Requirements = dto.Requirements,
                Location = dto.Location,
                JobType = dto.JobType,
                SalaryRange = dto.SalaryRange,
                Status = dto.Status,
                ExpiryDate = dto.ExpiryDate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _jobRepository.AddAsync(job);
            return new JobDto
            {
                JobId = job.JobId,
                CompanyId = job.CompanyId,
                JobTitle = job.JobTitle,
                JobDescription = job.JobDescription,
                Requirements = job.Requirements,
                Location = job.Location,
                JobType = job.JobType,
                SalaryRange = job.SalaryRange,
                Status = job.Status,
                ExpiryDate = job.ExpiryDate,
                CreatedAt = job.CreatedAt,
                UpdatedAt = job.UpdatedAt
            };
        }

    }
}

