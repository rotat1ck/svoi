using Microsoft.EntityFrameworkCore;
using Svoi.API.Data;
using Svoi.API.Models;

namespace Svoi.API.Repositories.Auth.Verify {
    public class VerifyRepository : IVerifyRepository {
        private readonly ApplicationDbContext context;

        public VerifyRepository(ApplicationDbContext context) {
            this.context = context;
        }

        public async Task<PhoneVerification?> GetVerificationByCheckIdAsync(string check_id) {
            return await context.PhoneVerifications.FirstOrDefaultAsync(v => v.check_id == check_id);
        }

        public async Task<PhoneVerification?> GetVerificationByPhoneAsync(string phone) {
            return await context.PhoneVerifications.FirstOrDefaultAsync(v => v.phone == phone);
        }

        public async Task<PhoneVerification> CreateVerificationAsync(PhoneVerification verification) {
            context.PhoneVerifications.Add(verification);
            await context.SaveChangesAsync();
            return verification;
        }

        public async Task<PhoneVerification> UpdateVerificationAsync(PhoneVerification verification) {
            verification.updated_at = DateTime.UtcNow;
            context.PhoneVerifications.Update(verification);
            await context.SaveChangesAsync();
            return verification;
        }
    }
}
