using AutoMapper;
using Crypto = BCrypt.Net.BCrypt;

using Svoi.API.Models;
using Svoi.API.DTO.Requests.Auth;
using Svoi.API.Exceptions;
using Svoi.API.Services.JWT;
using Svoi.API.DTO.Responses.Auth;
using Svoi.API.Repositories.Auth;

namespace Svoi.API.Services.Auth {
    public class UserService : IUserService {
        private readonly IUserRepository repository;
        private readonly IJWTService jwt;
        private readonly IMapper mapper;

        public UserService(IUserRepository repository, IJWTService jwt, IMapper mapper) {
            this.repository = repository;
            this.jwt = jwt;
            this.mapper = mapper;
        }

        public async Task<LoginResponse> CreateAsync(CreateUserRequest request) {
            var usernameCheck = await repository.GetByUsernameAsync(request.Username);
            if (usernameCheck != null) {
                throw new InvalidOperationException("User with this username already exists");
            }

            var user = mapper.Map<User>(request);
            user.password = Crypto.HashPassword(request.Password, workFactor: 12);

            var createdUser = await repository.CreateAsync(user);
            var response = mapper.Map<LoginResponse>(createdUser);
            response.token = jwt.GenerateToken(createdUser);
            return response;
        }

        public async Task<LoginResponse> UsernameLoginAsync(UsernameLoginRequest request) {
            var user = await repository.GetByUsernameAsync(request.Username); // опционально, для безопастности можно удалить
            if (user == null) {
                throw new NotFoundException("User not found");
            }

            if (!Crypto.Verify(request.Password, user.password)) {
                throw new UnauthorizedAccessException("Invalid username or password");
            }

            //user.updated_at = DateTime.UtcNow; реализовать позже

            var response = mapper.Map<LoginResponse>(user);
            response.token = jwt.GenerateToken(user);
            return response;
        }
    }
}
