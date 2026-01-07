using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HireLinkAPI.Controllers
{
    [Authorize(Roles = "Company")]
    [Route("api/[controller]")]
    public class CompanyController : Controller
    {
        private readonly ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        [HttpGet("profile/{id}")]
        public async Task<IActionResult> Profile(int id)
        {
            var company = await _companyService.GetCompanyByIdAsync(id);
            // if (company == null)
            //     return NotFound(new { success = false, message = "Company not found." });

            return Ok(new { success = true, data = company });
        }

        [HttpPut("update-profile/{id}")]
        public async Task<IActionResult> UpdateProfile(int id, [FromBody] CompanyProfileDto companyProfileDto)
        {
            var updatedProfile = await _companyService.UpdateCompanyProfileAsync(id, companyProfileDto);
            // if (updatedProfile==null)
            //     return NotFound(new { success = false, message = "Company not found." });

            return Ok(new { success = true, data=updatedProfile });
        }

    }
}

