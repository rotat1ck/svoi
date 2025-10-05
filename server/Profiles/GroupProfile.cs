using AutoMapper;
using Svoi.API.DTO.Requests.Groups;
using Svoi.API.DTO.Responses.Groups;
using Svoi.API.Models;

namespace Svoi.API.Profiles {
    public class GroupProfile : Profile {
        public GroupProfile() {
            CreateMap<CreateGroupRequest, Group>();
            CreateMap<Group, GroupResponse>();
        }
    }
}
