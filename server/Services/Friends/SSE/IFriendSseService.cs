using Svoi.API.DTO.Requests.Friends;
using Svoi.API.DTO.Responses.Friends;
using Svoi.API.Models;

namespace Svoi.API.Services.Friends.SSE {
    public interface IFriendSseService {
        Task SubscribeAsync(string requesterId, StreamWriter writer, CancellationToken cancellationToken);
        Task PublishAsync(GeoPosResponse geoPos);
        Task SendEventAsync(GeoPosResponse pos, StreamWriter writer);
    }
}
