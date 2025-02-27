using HireLink.Models.Models;

namespace HireLink.DataAccess.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task AddUserAsync(User user);
        Task<bool> UserExistsAsync(string email);
        Task UpdateUserAsync(User user);
    }
}