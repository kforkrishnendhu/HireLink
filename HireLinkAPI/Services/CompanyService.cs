using System;

namespace HireLinkAPI.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IMapper _mapper;

        public CompanyService(ICompanyRepository companyRepository, IMapper mapper)
        {
            _companyRepository = companyRepository;
            _mapper = mapper;
        }

        public async Task<CompanyProfileDto?> GetCompanyByIdAsync(int id)
        {
            var company = await _companyRepository.GetCompanyByIdAsync(id);
            if (company == null)
                throw new NotFoundException("Company not found");
            var dto = _mapper.Map<CompanyProfileDto>(company);
            dto.IsProfileCompleted = IsCompanyProfileCompleted(company);
            return dto;
        }

        private bool IsCompanyProfileCompleted(Company company)
        {
            return
                !string.IsNullOrWhiteSpace(company.CompanyName) &&
                !string.IsNullOrWhiteSpace(company.Industry) &&
                !string.IsNullOrWhiteSpace(company.Location) &&
                !string.IsNullOrWhiteSpace(company.CompanySize) &&
                !string.IsNullOrWhiteSpace(company.CompanyLogo);
        }

        public async Task<CompanyProfileDto?> UpdateCompanyProfileAsync(int companyId, CompanyProfileDto updatedCompanyProfileDto)
        {
            var company = await _companyRepository.GetCompanyByIdAsync(companyId);
            if (company == null) 
                throw new NotFoundException("Company not found");

            _mapper.Map(updatedCompanyProfileDto, company);
            await _companyRepository.UpdateAsync(company);

            var resultDto = _mapper.Map<CompanyProfileDto>(company);
            resultDto.IsProfileCompleted = IsCompanyProfileCompleted(company);

            return resultDto;
        }
    }
}

