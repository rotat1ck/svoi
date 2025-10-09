using AutoMapper;
using Svoi.API.DTO.Requests.Freinds;
using Svoi.API.DTO.Responses.Friends;
using Svoi.API.Models;

namespace Svoi.API.Profiles {
    public class FriendProfile : Profile {
        public FriendProfile() {
            CreateMap<CreateFriendRequest, Friend>();
            CreateMap<CreateFriendRequest, UpdateFriendRequest>();
            CreateMap<UpdateFriendRequest, Friend>();
            CreateMap<Friend, FriendResponse>();
        }
    }
}
