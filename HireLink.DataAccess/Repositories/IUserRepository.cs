using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace HireLink.DataAccess.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        //here in this repository We add only custom methods specific to User (like GetUserByEmailAsync).

        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(int id);
        Task<bool> UserExistsAsync(string email);

        // Job Seeker Management
        Task<PaginatedResult<JobSeekerDto>> GetAllJobSeekersAsync(int page, int pageSize, string? search);
        Task<User?> GetJobSeekerByIdAsync(int id);

        // Company Management
        Task<PaginatedResult<CompanyDto>> GetAllCompaniesAsync(int page, int pageSize, string? search);
        Task<User?> GetCompanyByIdAsync(int id);
        Task<User?> GetUserByRefreshTokenAsync(string refreshToken);
    }
}