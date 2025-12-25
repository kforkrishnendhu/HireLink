using System;
namespace HireLinkAPI.Services
{
	public class JobService :IJobService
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
    }
}

