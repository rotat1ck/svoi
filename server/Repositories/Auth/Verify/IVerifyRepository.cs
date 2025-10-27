using Svoi.API.Models;

namespace Svoi.API.Repositories.Auth.Verify {
    public interface IVerifyRepository {
        Task<PhoneVerification?> GetVerificationByCheckIdAsync(string check_id);
        Task<PhoneVerification?> GetVerificationByPhoneAsync(string phone);

        Task<PhoneVerification> CreateVerificationAsync(PhoneVerification verification);
        Task<PhoneVerification> UpdateVerificationAsync(PhoneVerification verification);
    }
}
