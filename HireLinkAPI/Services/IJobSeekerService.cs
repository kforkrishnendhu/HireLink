using System;
namespace HireLinkAPI.Services
{
    public interface IJobSeekerService
    {
        Task<JobSeekerProfileDto> GetJobSeekerByIdAsync(int userId);
        Task<JobSeekerProfileDto> UpdateJobSeekerProfileAsync(int userId, JobSeekerProfileDto profileDto);
    }
}