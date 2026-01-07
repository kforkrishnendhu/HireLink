using System;
namespace HireLink.DataAccess.Repositories
{
	public interface IJobSeekerRepository : IRepository<JobSeeker>
    {
        Task<JobSeeker?> GetJobSeekerByIdAsync(int id);
    }
}

