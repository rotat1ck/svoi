using Svoi.API.Models;

namespace Svoi.API.Repositories.Friends {
    public interface IFriendRepository {
        // ~
        Task<Friend?> GetFriendByIdAsync(string requestId);
        Task<Friend?> GetFriendByUserIdsAsync(string userId1, string userId2);
        Task<List<Friend>> GetFriendsAsync(string requesterId);
        Task<List<User>> SearchUsersByUsernameAsync(string username);
        Task<User?> ValidateUserIdAsync(string userId);
        Task<GeoPos?> GetGeoPosByUserIdAsync(string userId);
        Task<List<GeoPos>> GetFriendsGeoPosAsync(string requesterId);

        // CRUD
        Task<Friend> CreateFriendAsync(Friend friend);
        Task<GeoPos> CreateGeoPosAsync(GeoPos geoPos);
        Task<GeoPos> UpdateGeoPosAsync(GeoPos geoPos);
        Task<Friend> UpdateFriendAsync(Friend friend);
        Task RemoveFriendAsync(Friend friend);
    }
}
