using Svoi.API.Models;

namespace Svoi.API.Repositories.Auth {
    public interface IUserRepository {
        // Check methods
        Task<User?> GetByIdAsync(string id);
        Task<User?> GetByPhoneAsync(string phone);
        Task<User?> GetByUsernameAsync(string username);
        Task<PhoneVerification?> GetPhoneVerificationAsync(string phone);

        // Data methods
        Task<User> CreateUserAsync(User user);
        Task<User> UpdateUserAsync(User user);
    }
}
