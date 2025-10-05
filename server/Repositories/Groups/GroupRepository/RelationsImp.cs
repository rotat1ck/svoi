using Microsoft.EntityFrameworkCore;
using Svoi.API.Enums;
using Svoi.API.Models;

namespace Svoi.API.Repositories.Groups.GroupRepository {
    public partial class GroupRepository : IGroupRepository {
        public async Task<List<Relation>> GetRelationsAsync(string id) {
            Guid userId = Guid.Parse(id);

            return await context.Relations
                .Where(r => r.user_id == userId)
                .ToListAsync();
        }

        public async Task<List<Relation>> GetAcceptedRelationsAsync(string id) {
            Guid userId = Guid.Parse(id);

            return await context.Relations
               .Where(r => r.user_id == userId && r.status == (int)InviteStatusesEnum.Accepted)
               .ToListAsync();
        }

        public async Task<User?> ValidateUserIdAsync(string id) {
            Guid userId = Guid.Parse(id);
            return await context.Users.FirstOrDefaultAsync(u => u.id == userId);
        }

        public async Task<Relation?> GetRelationByIdAsync(string id) {
            Guid relationId = Guid.Parse(id);
            return await context.Relations.FirstOrDefaultAsync(r => r.id == relationId);
        }

        public async Task<Relation> CreateRelationAsync(Relation relation) {
            context.Relations.Add(relation);
            await context.SaveChangesAsync();
            return relation;
        }

        public async Task<Relation> UpdateRelationAsync(Relation relation) {
            relation.updated_at = DateTime.UtcNow;
            context.Relations.Update(relation);
            await context.SaveChangesAsync();
            return relation;
        }

        public async Task RemoveRelationAsync(Relation relation) {
            context.Relations.Remove(relation);
            await context.SaveChangesAsync();
        }   
    }
}
