namespace HireLinkAPI.Services
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper; // AutoMapper instance

        public AdminService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        //jobseeker mngmnt
        public async Task<PaginatedResult<JobSeekerDto>> GetAllJobSeekersAsync(int page, int pageSize, string? search)
        {
            var paginatedJobSeekers = await _userRepository.GetAllJobSeekersAsync(page, pageSize, search);

            return new PaginatedResult<JobSeekerDto>
            {
                Users = _mapper.Map<List<JobSeekerDto>>(paginatedJobSeekers.Users),
                TotalCount = paginatedJobSeekers.TotalCount
            };

           
        }

        public async Task<JobSeekerDto?> GetJobSeekerByIdAsync(int id)
        {
            var jobSeeker = await _userRepository.GetJobSeekerByIdAsync(id);
            return jobSeeker == null ? null : _mapper.Map<JobSeekerDto>(jobSeeker);
        }

        public async Task<bool> UpdateJobSeekerAsync(int id, JobSeekerDto updatedJobSeekerDto)
        {
            var existingUser = await _userRepository.GetJobSeekerByIdAsync(id);
            if (existingUser == null) return false;

            _mapper.Map(updatedJobSeekerDto, existingUser); //AutoMapper updates only changed fields

            await _userRepository.UpdateAsync(existingUser);
            return true;
        }

        public async Task<bool> DeleteJobSeekerAsync(int id)
        {
            var jobSeeker = await _userRepository.GetJobSeekerByIdAsync(id);
            if (jobSeeker == null) return false;

            await _userRepository.DeleteAsync(jobSeeker);
            return true;
        }

        //company mngmnt
        public async Task<PaginatedResult<CompanyDto>> GetAllCompaniesAsync(int page, int pageSize, string? search)
        {
            var paginatedCompanies = await _userRepository.GetAllCompaniesAsync(page, pageSize, search);

            return new PaginatedResult<CompanyDto>
            {
                Users = _mapper.Map<List<CompanyDto>>(paginatedCompanies.Users),
                TotalCount = paginatedCompanies.TotalCount
            };
        }

        public async Task<CompanyDto?> GetCompanyByIdAsync(int id)
        {
            var company = await _userRepository.GetCompanyByIdAsync(id);
            return company == null ? null : _mapper.Map<CompanyDto>(company); // Mapping User to CompanyDto
        }


        public async Task<bool> UpdateCompanyAsync(int id, CompanyDto updatedCompanyDto)
        {
            var existingUser = await _userRepository.GetCompanyByIdAsync(id);
            if (existingUser == null) return false;

            _mapper.Map(updatedCompanyDto, existingUser); // AutoMapper handles field updates

            await _userRepository.UpdateAsync(existingUser);
            return true;
        }

        public async Task<bool> DeleteCompanyAsync(int id)
        {
            var company = await _userRepository.GetCompanyByIdAsync(id);
            if (company == null) return false;

            await _userRepository.DeleteAsync(company);
            return true;
        }
    }
}

