using AutoMapper;
using Svoi.API.Repositories.Groups;
using Svoi.API.DTO.Requests.Groups;
using Svoi.API.DTO.Responses.Groups;
using Svoi.API.Models;
using Svoi.API.Exceptions;

namespace Svoi.API.Services.Groups.GroupService {
    public partial class GroupService : IGroupService {
        private readonly IGroupRepository repository;
        private readonly IMapper mapper;

        public GroupService(IGroupRepository repository, IMapper mapper) {
            this.repository = repository;
            this.mapper = mapper;
        }

        public async Task<GroupResponse> CreateGroupAsync(CreateGroupRequest request, string requesterId) {
            var group = mapper.Map<Group>(request);
            group.owner_user_id = Guid.Parse(requesterId);

            var userGroups = await repository.GetGroupsAsync(requesterId);
            if (userGroups.Count >= 3) {
                throw new LimitExceededException("Достигнут лимит групп");
            }
            group = await repository.CreateGroupAsync(group);
            return mapper.Map<GroupResponse>(group);
        }

        public async Task<List<GroupResponse>> GetGroupsAsync(string userId) {
            var groups = await repository.GetGroupsAsync(userId);
            return mapper.Map<List<GroupResponse>>(groups);
        }
    }
}
