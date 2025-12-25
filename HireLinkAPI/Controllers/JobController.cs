using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HireLinkAPI.Controllers
{
    [Route("api/[controller]")]
    public class JobController : Controller
    {
        private readonly IJobService _jobService;

        public JobController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpGet("jobs")]
        public async Task<IActionResult> GetAllJobs(int companyId, [FromQuery] int page, [FromQuery] int pageSize, [FromQuery] string? search = null)
        {
            var result = await _jobService.GetAllJobsAsync(companyId, page, pageSize, search);
            return Ok(new
            {
                success = true,
                data = new
                {
                    jobs = result.Items,
                    totalCount = result.TotalCount
                }
            });

        }

        [HttpGet("jobs/{id}")]
        public async Task<IActionResult> GetJobById(int id)
        {
            var job = await _jobService.GetJobByIdAsync(id);
            if (job == null)
                return NotFound(new { success = false, message = "Job not found." });

            return Ok(new { success = true, data = job });
        }

        [HttpDelete("delete-job/{jobId}")]
        public async Task<IActionResult> DeleteJob(int jobId)
        {
            var isDeleted = await _jobService.DeleteJobAsync(jobId);
            if (!isDeleted)
                return NotFound(new { success = false, message = "Job not found or already deleted." });

            return Ok(new { success = true, message = "Job deleted successfully." });
        }
    }
}

