using Svoi.API.DTO.Requests;
using Svoi.API.DTO.Requests.Auth;
using Svoi.API.DTO.Responses;

namespace Svoi.API.Services {
    public interface IUserService {
        Task<UserResponse> CreateAsync(CreateUserRequest request);
        Task<UserResponse> UsernameLoginAsync(UsernameLoginRequest request);
    }
}
