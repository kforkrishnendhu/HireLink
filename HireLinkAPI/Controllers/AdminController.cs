namespace HireLinkAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("jobseekers")]
        public async Task<IActionResult> GetAllJobSeekers()
        {
            var jobSeekers = await _adminService.GetAllJobSeekersAsync();
            return Ok(new { success = true, data = jobSeekers });
        }

        [HttpGet("jobseekers/{id}")]
        public async Task<IActionResult> GetJobSeekerById(int id)
        {
            var jobSeeker = await _adminService.GetJobSeekerByIdAsync(id);
            if (jobSeeker == null)
                return NotFound(new { success = false, message = "Job Seeker not found." });

            return Ok(new { success = true, data = jobSeeker });
        }

        [HttpPut("update-jobseekers/{id}")]
        public async Task<IActionResult> UpdateJobSeeker(int id, [FromBody] User updatedUser)
        {
            var isUpdated = await _adminService.UpdateJobSeekerAsync(id, updatedUser);
            if (!isUpdated)
                return NotFound(new { success = false, message = "Job Seeker not found." });

            return Ok(new { success = true, message = "Job Seeker updated successfully." });
        }

        [HttpDelete("delete-jobseekers/{id}")]
        public async Task<IActionResult> DeleteJobSeeker(int id)
        {
            var isDeleted = await _adminService.DeleteJobSeekerAsync(id);
            if (!isDeleted)
                return NotFound(new { success = false, message = "Job Seeker not found." });

            return Ok(new { success = true, message = "Job Seeker deleted successfully." });
        }

        [HttpGet("companies")]
        public async Task<IActionResult> GetAllCompanies()
        {
            var companies = await _adminService.GetAllCompaniesAsync();
            return Ok(new { success = true, data = companies });
        }

        [HttpDelete("delete-company/{id}")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            var isDeleted = await _adminService.DeleteCompanyAsync(id);
            if (!isDeleted)
                return NotFound(new { success = false, message = "Company not found." });

            return Ok(new { success = true, message = "Company deleted successfully." });
        }
    }
}

