using Svoi.API.Models;

namespace Svoi.API.Repositories.Groups {
    public interface IGroupRepository {
        /* 
         * Groups
        */

        // ~
        Task<List<Group>> GetUserGroupsAsync(string id);
        Task<List<Group>> GetGroupsAsync(string id);
        Task<Group?> GetGroupByIdAsync(string id);

        // CRUD
        Task<Group> CreateGroupAsync(Group group);
        Task<Group> UpdateGroupAsync(Group group);
        Task RemoveGroupAsync(Group group);


        /*
         * Relations
        */

        // ~ 
        Task<List<Relation>> GetRelationsAsync(string id);
        Task<List<Relation>> GetAcceptedRelationsAsync(string id);
        Task<User?> ValidateUserIdAsync(string id);
        Task<Relation?> GetRelationByIdAsync(string id);

        // CRUD 
        Task<Relation> CreateRelationAsync(Relation relation);
        Task<Relation> UpdateRelationAsync(Relation relation);
        Task RemoveRelationAsync(Relation relation);



    }
}
