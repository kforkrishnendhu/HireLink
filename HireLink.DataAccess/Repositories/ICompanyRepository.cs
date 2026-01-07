namespace HireLink.DataAccess.Repositories
{
	public interface ICompanyRepository : IRepository<Company>
    {
        Task<Company?> GetCompanyByIdAsync(int id);
    }
}

