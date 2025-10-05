using Microsoft.EntityFrameworkCore;
using Svoi.API.Data;
using Svoi.API.Enums;
using Svoi.API.Models;

namespace Svoi.API.Repositories.Groups.GroupRepository {
    public partial class GroupRepository : IGroupRepository {
        public readonly ApplicationDbContext context;

        public GroupRepository(ApplicationDbContext context) {
            this.context = context;
        }

        public async Task<List<Group>> GetGroupsAsync(string id) {
            Guid userId = Guid.Parse(id);

            var userGroups = await GetUserGroupsAsync(id);

            var joinedRelations = await context.Relations
                .Where(r => r.user_id == userId && r.status == (int)InviteStatusesEnum.Accepted)
                .Select(r => r.group_id)
                .ToListAsync();

            var joinedGroups = await context.Groups
                .Where(g => joinedRelations.Contains(g.id))
                .ToListAsync();

            return userGroups.Concat(joinedGroups).ToList();
        }

        public async Task<List<Group>> GetUserGroupsAsync(string id) {
            Guid userId = Guid.Parse(id);
            return await context.Groups.Where(g => g.owner_user_id == userId).ToListAsync();
        }

        public async Task<Group?> GetGroupByIdAsync(string id) {
            Guid groupId = Guid.Parse(id);
            return await context.Groups.FirstOrDefaultAsync(g => g.id == groupId);
        }

        public async Task<Group> CreateGroupAsync(Group group) {
            context.Groups.Add(group);
            await context.SaveChangesAsync();
            return group;
        }

        public async Task<Group> UpdateGroupAsync(Group group) {
            group.updated_at = DateTime.UtcNow;
            context.Groups.Update(group);
            await context.SaveChangesAsync();
            return group;
        }

        public async Task RemoveGroupAsync(Group group) {
            context.Groups.Remove(group);
            await context.SaveChangesAsync();
        }
    }
}
