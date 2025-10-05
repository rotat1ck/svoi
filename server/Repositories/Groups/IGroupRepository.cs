using Svoi.API.Models;

namespace Svoi.API.Repositories.Groups {
    public interface IGroupRepository {
        /* 
         * Groups
        */

        // ~
        Task<List<Group>> GetUserGroupsAsync(string id);
        Task<List<Group>> GetGroupsAsync(string id);

        // CRUD
        Task<Group> CreateAsync(Group group);
        Task<Group> UpdateAsync(Group group);
        void RemoveAsync(Group group);


        /*
         * Relations
        */

        // ~ 
        Task<List<Relation>> GetRelationsAsync(string id);
        Task<List<Relation>> GetAcceptedRelationsAsync(string id);
        Task<User?> ValidateUserId(string id);

        // CRUD 
        Task<Relation> CreateRelationAsync(Relation relation);

        
    }
}
