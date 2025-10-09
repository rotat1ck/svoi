using AutoMapper;

using Svoi.API.Models;
using Svoi.API.DTO.Requests.Auth;
using Svoi.API.DTO.Responses.Auth;

namespace Svoi.API.Profiles {
    public class UserProfile : Profile {
        public UserProfile() {
            CreateMap<CreateUserRequest, User>();
            CreateMap<User, LoginResponse>();
        }
    }
}
