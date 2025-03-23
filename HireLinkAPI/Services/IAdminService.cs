
namespace HireLinkAPI.Services
{
    public interface IAdminService
    {
        //JobSeeker mngmnt
        Task<PaginatedResult<JobSeekerDto>> GetAllJobSeekersAsync(int page, int pageSize, string? search);
        Task<JobSeekerDto?> GetJobSeekerByIdAsync(int id);
        Task<bool> UpdateJobSeekerAsync(int id, JobSeekerDto updatedUser);
        Task<bool> DeleteJobSeekerAsync(int id);

        //Company mngmnt
        Task<PaginatedResult<CompanyDto>> GetAllCompaniesAsync(int page, int pageSize, string? search);
        Task<CompanyDto?> GetCompanyByIdAsync(int id);
        Task<bool> UpdateCompanyAsync(int id, CompanyDto updatedUser);
        Task<bool> DeleteCompanyAsync(int id);
    }
}

