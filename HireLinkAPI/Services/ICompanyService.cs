using System;
namespace HireLinkAPI.Services
{
	public interface ICompanyService
	{
        Task<CompanyProfileDto?> GetCompanyByIdAsync(int id);
        Task<CompanyProfileDto> UpdateCompanyProfileAsync(int companyId, CompanyProfileDto updatedCompanyProfileDto);
    }
}

