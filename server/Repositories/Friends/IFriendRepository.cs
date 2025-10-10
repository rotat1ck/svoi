using Svoi.API.Models;

namespace Svoi.API.Repositories.Friends {
    public interface IFriendRepository {
        // ~
        Task<Friend?> GetFriendByIdAsync(string requestId);
        Task<Friend?> GetFriendByUserIdsAsync(string userId1, string userId2);
        Task<List<Friend>> GetFriendsAsync(string requesterId);
        Task<List<User>> SearchUsersByUsernameAsync(string username);
        Task<User?> ValidateUserIdAsync(string userId);

        // CRUD
        Task<Friend> CreateFriendAsync(Friend friend);
        Task<Friend> UpdateFriendAsync(Friend friend);
        Task RemoveFriendAsync(Friend friend);
    }
}
