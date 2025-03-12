namespace HireLinkAPI.Services
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepository;

        public AdminService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        //jobseeker mngmnt
        public async Task<IEnumerable<JobSeekerDto>> GetAllJobSeekersAsync()
        {
            return await _userRepository.GetAllJobSeekersAsync();
        }

        public async Task<User?> GetJobSeekerByIdAsync(int id)
        {
            return await _userRepository.GetJobSeekerByIdAsync(id);
        }

        public async Task<bool> UpdateJobSeekerAsync(int id, User updatedUser)
        {
            var existingUser = await _userRepository.GetJobSeekerByIdAsync(id);
            if (existingUser == null) return false;

            existingUser.FullName = updatedUser.FullName;
            existingUser.Email = updatedUser.Email;

            await _userRepository.UpdateUserAsync(existingUser);
            return true;
        }

        public async Task<bool> DeleteJobSeekerAsync(int id)
        {
            var jobSeeker = await _userRepository.GetJobSeekerByIdAsync(id);
            if (jobSeeker == null) return false;

            await _userRepository.DeleteUserAsync(jobSeeker);
            return true;
        }

        //company mngmnt
        public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync()
        {
            return await _userRepository.GetAllCompaniesAsync();
        }

        public async Task<User?> GetCompanyByIdAsync(int id)
        {
            return await _userRepository.GetCompanyByIdAsync(id);
        }

        public async Task<bool> UpdateCompanyAsync(int id, User updatedUser)
        {
            var existingUser = await _userRepository.GetCompanyByIdAsync(id);
            if (existingUser == null) return false;

            existingUser.FullName = updatedUser.FullName;
            existingUser.Email = updatedUser.Email;

            await _userRepository.UpdateUserAsync(existingUser);
            return true;
        }

        public async Task<bool> DeleteCompanyAsync(int id)
        {
            var company = await _userRepository.GetCompanyByIdAsync(id);
            if (company == null) return false;

            await _userRepository.DeleteUserAsync(company);
            return true;
        }
    }
}

