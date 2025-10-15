using Svoi.API.DTO.Requests.Freinds;
using Svoi.API.DTO.Requests.Friends;
using Svoi.API.DTO.Responses.Friends;
using Svoi.API.Models;

namespace Svoi.API.Services.Friends {
    public interface IFriendService {
        // ~
        Task<List<FriendResponse>> GetFriendsAsync(string requesterId);
        Task<List<SearchResponse>> SearchUsersByUsernameAsync(string username, string requesterId);
        Task<List<GeoPosResponse>> GetFriendsGeoPosAsync(string requesterId);

        // CRUD
        Task<FriendResponse> CreateFriendAsync(CreateFriendRequest request, string requesterId);
        Task<FriendResponse> UpdateFriendAsync(UpdateFriendRequest request, string requesterId);
        Task<GeoPosResponse> UpdateGeoPosAsync(GeoPosRequest request, string requesterId);
        Task RemoveFriendAsync(RemoveFriendRequest request, string requesterId);
    }
}
