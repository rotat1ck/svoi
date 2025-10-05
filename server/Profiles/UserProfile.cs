using AutoMapper;

using Svoi.API.Models;
using Svoi.API.DTO.Requests;
using Svoi.API.DTO.Responses;

namespace Svoi.API.Profiles {
    public class UserProfile : Profile {
        public UserProfile() {
            CreateMap<CreateUserRequest, User>();
            CreateMap<User, UserResponse>();
        }
    }
}
