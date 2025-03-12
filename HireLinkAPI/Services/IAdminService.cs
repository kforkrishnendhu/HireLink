
namespace HireLinkAPI.Services
{
    public interface IAdminService
    {
        //JobSeeker mngmnt
        Task<IEnumerable<JobSeekerDto>> GetAllJobSeekersAsync();
        Task<User?> GetJobSeekerByIdAsync(int id);
        Task<bool> UpdateJobSeekerAsync(int id, User updatedUser);
        Task<bool> DeleteJobSeekerAsync(int id);

        //Company mngmnt
        Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync();
        Task<User?> GetCompanyByIdAsync(int id);
        Task<bool> UpdateCompanyAsync(int id, User updatedUser);
        Task<bool> DeleteCompanyAsync(int id);
    }
}

