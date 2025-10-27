using Microsoft.EntityFrameworkCore;
using Svoi.API.Data;
using Svoi.API.Enums;
using Svoi.API.Models;

namespace Svoi.API.Repositories.Auth {
    public class UserRepository : IUserRepository {
        private readonly ApplicationDbContext context;

        public UserRepository(ApplicationDbContext context) {
            this.context = context;
        }

        public async Task<User?> GetByIdAsync(string id) {
            Guid userId = Guid.Parse(id);
            return await context.Users.FirstOrDefaultAsync(u => u.id == userId);
        }

        public async Task<User?> GetByUsernameAsync(string username) {
            return await context.Users.FirstOrDefaultAsync(u => u.username.ToLower() == username.ToLower());
        }

        public async Task<User?> GetByPhoneAsync(string phone) {
            return await context.Users.FirstOrDefaultAsync(u => u.phone == phone);
        }

        public async Task<PhoneVerification?> GetPhoneVerificationAsync(string phone) {
            return await context.PhoneVerifications.FirstOrDefaultAsync(v =>
                v.phone == phone &&
                v.status == (int)VerificationEnum.Success
            );
        }

        public async Task<User> CreateUserAsync(User user) {
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateUserAsync(User user) {
            user.updated_at = DateTime.UtcNow;
            context.Users.Update(user);
            await context.SaveChangesAsync();
            return user;
        }
    }
}
