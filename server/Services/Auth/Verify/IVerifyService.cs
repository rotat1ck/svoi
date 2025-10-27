using Svoi.API.DTO.Requests.Auth;
using Svoi.API.Enums;

namespace Svoi.API.Services.Auth.Verify {
    public interface IVerifyService {
        Task SubscribeAsync(PhoneVerificationRequest request, StreamWriter writer, CancellationToken cancellationToken);
        Task PublishAsync(string check_id);
        Task SendResultAsync(int result, StreamWriter writer);
    }
}
