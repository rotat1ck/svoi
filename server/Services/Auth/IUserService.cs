using Svoi.API.DTO.Requests.Auth;
using Svoi.API.DTO.Responses.Auth;

namespace Svoi.API.Services.Auth {
    public interface IUserService {
        Task<LoginResponse> CreateAsync(CreateUserRequest request);
        Task<LoginResponse> UsernameLoginAsync(UsernameLoginRequest request);
        Task<LoginResponse> PhoneLoginAsync(PhoneLoginRequest request);
    }
}
