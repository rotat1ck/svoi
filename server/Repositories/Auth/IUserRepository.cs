using Svoi.API.Models;

namespace Svoi.API.Repositories.Auth {
    public interface IUserRepository {
        // Check methods
        Task<User?> GetByIdAsync(string id);
        Task<User?> GetByUsernameAsync(string username);

        // Data methods
        Task<User> CreateAsync(User user);
    }
}
