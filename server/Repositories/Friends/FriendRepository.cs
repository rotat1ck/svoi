using Microsoft.EntityFrameworkCore;
using Svoi.API.Data;
using Svoi.API.Enums;
using Svoi.API.Models;

namespace Svoi.API.Repositories.Friends {
    public class FriendRepository : IFriendRepository {
        private readonly ApplicationDbContext context;
        private readonly ApplicationCacheContext redis;

        public FriendRepository(ApplicationDbContext context, ApplicationCacheContext redis) {
            this.context = context;
            this.redis = redis;
        }

        public async Task<Friend?> GetFriendByIdAsync(string requestId) {
            Guid id = Guid.Parse(requestId);
            return await context.Friends.FirstOrDefaultAsync(f => f.id == id);
        }

        public async Task<Friend?> GetFriendByUserIdsAsync(string userId1, string userId2) {
            Guid id1 = Guid.Parse(userId1);
            Guid id2 = Guid.Parse(userId2);

            var friend = await context.Friends.FirstOrDefaultAsync(f =>
                (f.user_id_requester == id1 || f.user_id_receiver == id1) &&
                (f.user_id_requester == id2 || f.user_id_receiver == id2)
            );
            return friend;
        }

        public async Task<List<User>> SearchUsersByUsernameAsync(string username) {
            var users = await context.Users
                .Where(u => u.username.Contains(username))
                .ToListAsync();

            return users;
        }

        public async Task<User?> ValidateUserIdAsync(string userId) {
            Guid id = Guid.Parse(userId);
            return await context.Users.FirstOrDefaultAsync(u => u.id == id);
        }

        public async Task<List<Friend>> GetFriendsAsync(string requesterId) {
            Guid userId = Guid.Parse(requesterId);

            var friends = await context.Friends.Where(f => f.user_id_requester == userId || f.user_id_receiver == userId).ToListAsync();
            return friends;
        }

        public async Task<Friend> CreateFriendAsync(Friend friend) {
            context.Friends.Add(friend);
            await context.SaveChangesAsync();
            return friend;
        }

        public async Task<Friend> UpdateFriendAsync(Friend friend) {
            friend.updated_at = DateTime.UtcNow;
            context.Friends.Update(friend);
            await context.SaveChangesAsync();
            return friend;
        }  

        public async Task<GeoPos> CreateGeoPosAsync(GeoPos geoPos) {
            context.GeoPositions.Add(geoPos);
            await context.SaveChangesAsync();
            await redis.SetAsync($"geopos:{geoPos.user_id}", geoPos);
            return geoPos;
        }

        public async Task<GeoPos> UpdateGeoPosAsync(GeoPos geoPos) {
            geoPos.updated_at = DateTime.UtcNow;
            context.GeoPositions.Update(geoPos);
            await context.SaveChangesAsync();
            await redis.SetAsync($"geopos:{geoPos.user_id}", geoPos);
            return geoPos;
        }

        public async Task RemoveFriendAsync(Friend friend) {
            context.Friends.Remove(friend);
            await context.SaveChangesAsync();
        }

        public async Task<GeoPos?> GetGeoPosByUserIdAsync(string userId) {
            return await context.GeoPositions.FirstOrDefaultAsync(p => p.user_id == Guid.Parse(userId));
        }

        public async Task<List<GeoPos>> GetFriendsGeoPosAsync(string requesterId) {
            Guid id = Guid.Parse(requesterId);

            var acceptedFriendsIds = await context.Friends
                .Where(f =>
                    (f.user_id_requester == id || f.user_id_receiver == id) &&
                    f.status == (int)InviteStatusesEnum.Accepted)
                .Select(f => f.user_id_requester == id ? f.user_id_receiver : f.user_id_requester)
                .ToListAsync();

            var tasks = acceptedFriendsIds.Select(async friendId => {
                var geopos = await redis.GetAsync<GeoPos>($"geopos:{friendId}");
                if (geopos != null) {
                    return geopos;
                } else {
                    return await context.GeoPositions.FirstOrDefaultAsync(p => p.user_id == friendId);
                }
            });
            var results = await Task.WhenAll(tasks);
                                                     
            return results.Where(geopos => geopos != null).ToList()!;
        }
    }
}
