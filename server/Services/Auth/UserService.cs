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
            var usernameCheck = await repository.GetByUsernameAsync(request.username);
            if (usernameCheck != null) {
                throw new InvalidActionException("Выбранное имя пользователя уже занято");
            }

            var verificationCheck = await repository.GetPhoneVerificationAsync(request.phone);
            if (verificationCheck == null) {
                throw new InvalidActionException("Номер телефона не верифицирован");
            }

            var user = mapper.Map<User>(request);
            user.password = Crypto.HashPassword(request.password, workFactor: 12);

            var createdUser = await repository.CreateUserAsync(user);
            var response = mapper.Map<LoginResponse>(createdUser);
            response.token = jwt.GenerateToken(createdUser);
            return response;
        }

        public async Task<LoginResponse> UsernameLoginAsync(UsernameLoginRequest request) {
            var user = await repository.GetByUsernameAsync(request.username);
            if (user == null) {
                throw new NotFoundException("Неверное имя пользователя или пароль");
            }

            if (!Crypto.Verify(request.password, user.password)) {
                throw new UnauthorizedAccessException("Неверное имя пользователя или пароль");
            }

            user = await repository.UpdateUserAsync(user);
            var response = mapper.Map<LoginResponse>(user);
            response.token = jwt.GenerateToken(user);
            return response;
        }

        public async Task<LoginResponse> PhoneLoginAsync(PhoneLoginRequest request) {
            var user = await repository.GetByPhoneAsync(request.phone);
            if (user == null) {
                throw new NotFoundException("Неверный номер телефона или пароль");
            }

            if (!Crypto.Verify(request.password, user.password)) {
                throw new UnauthorizedAccessException("Неверный номер телефона или пароль");
            }

            user = await repository.UpdateUserAsync(user);
            var response = mapper.Map<LoginResponse>(user);
            response.token = jwt.GenerateToken(user);
            return response;
        }
    }
}
