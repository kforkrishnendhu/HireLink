using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost("create")]
        public async Task<IActionResult> CreateJob([FromBody] JobCreateDto jobDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Invalid job data." });

            var createdJob = await _jobService.CreateJobAsync(jobDto);

            if (createdJob == null)
                return BadRequest(new { success = false, message = "Job creation failed." });

            return Ok(new
            {
                success = true,
                message = "Job created successfully.",
                data = createdJob
            });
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

