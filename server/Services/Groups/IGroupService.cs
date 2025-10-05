using Svoi.API.DTO.Requests.Groups;
using Svoi.API.DTO.Responses.Groups;

namespace Svoi.API.Services.Groups {
    public interface IGroupService {
        /* 
         * Groups
        */

        // ~
        Task<List<GroupResponse>> GetGroupsAsync(string userId);

        // CRUD
        Task<GroupResponse> CreateGroupAsync(CreateGroupRequest request, string creatorId);
        //Task<GroupResponse> UpdateAsync(UpdateGroupRequest request);

        /*
         * Relations
        */

        // ~ 
        Task<List<RelationResponse>> GetRelationsAsync(string userId);

        // CRUD 
        Task<RelationResponse> CreateRelationAsync(CreateRelationRequest request, string creatorId);
    }
}
