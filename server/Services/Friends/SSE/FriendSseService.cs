using System.Text.Json;
using AutoMapper;
using StackExchange.Redis;
using Svoi.API.DTO.Requests.Friends;
using Svoi.API.DTO.Responses.Friends;
using Svoi.API.Models;
using Svoi.API.Repositories.Friends;

namespace Svoi.API.Services.Friends.SSE {
    public class FriendSseService : IFriendSseService {
        private readonly IConnectionMultiplexer redis;
        private readonly IFriendRepository repository;
        
        public FriendSseService(IConnectionMultiplexer redis, IFriendRepository repository) {
            this.redis = redis;
            this.repository = repository;
        }

        public async Task SubscribeAsync(string requesterId, StreamWriter writer, CancellationToken cancellationToken) {
            var subscriber = redis.GetSubscriber();
            var friends = await repository.GetFriendsGeoPosAsync(requesterId);
            foreach (var friend in friends) {
                subscriber.Subscribe($"positions:{friend.user_id}", (channel, message) => {
                    if (cancellationToken.IsCancellationRequested) return;
                    var pos = JsonSerializer.Deserialize<GeoPosResponse>(message!);
                    Task.Run(async () => await SendEventAsync(pos, writer), cancellationToken);
                });
            }
        }

        public async Task PublishAsync(GeoPosResponse geoPos) {
            var subscriber = redis.GetSubscriber();
            var json = JsonSerializer.Serialize(geoPos);
            await subscriber.PublishAsync($"positions:{geoPos.user_id}", json);
        }

        public async Task SendEventAsync(GeoPosResponse pos, StreamWriter writer) {
            var json = JsonSerializer.Serialize(pos);
            await writer.WriteLineAsync($"data: {json}");
            await writer.WriteLineAsync();
            await writer.FlushAsync();
        }
    }
}
