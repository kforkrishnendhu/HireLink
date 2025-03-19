namespace HireLink.DataAccess.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        //here in this repository We add only custom methods specific to User (like GetUserByEmailAsync).

        Task<User?> GetUserByEmailAsync(string email);
        Task<bool> UserExistsAsync(string email);

        // Job Seeker Management
        Task<IEnumerable<JobSeekerDto>> GetAllJobSeekersAsync();
        Task<User?> GetJobSeekerByIdAsync(int id);

        // Company Management
        Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync();
        Task<User?> GetCompanyByIdAsync(int id);
        Task<User?> GetUserByRefreshTokenAsync(string refreshToken);
    }
}