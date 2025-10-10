using Svoi.API.DTO.Requests.Freinds;
using Svoi.API.DTO.Responses.Friends;

namespace Svoi.API.Services.Friends {
    public interface IFriendService {
        // ~
        Task<List<FriendResponse>> GetFriendsAsync(string requesterId);
        Task<List<SearchResponse>> SearchUsersByUsernameAsync(string username, string requesterId);

        // CRUD
        Task<FriendResponse> CreateFriendAsync(CreateFriendRequest request, string requesterId);
        Task<FriendResponse> UpdateFriendAsync(UpdateFriendRequest request, string requesterId);
        Task RemoveFriendAsync(RemoveFriendRequest request, string requesterId);
    }
}
