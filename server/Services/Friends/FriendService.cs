using AutoMapper;
using Svoi.API.Exceptions;
using Svoi.API.DTO.Requests.Freinds;
using Svoi.API.DTO.Responses.Friends;
using Svoi.API.Repositories.Friends;
using Svoi.API.Enums;
using Svoi.API.Models;
using Svoi.API.DTO.Requests.Friends;
using Svoi.API.Services.Friends.SSE;

namespace Svoi.API.Services.Friends {
    public class FriendService : IFriendService {
        private readonly IFriendRepository repository;
        private readonly IMapper mapper;
        private readonly IFriendSseService sse;

        public FriendService(IFriendRepository repository, IMapper mapper, IFriendSseService sse) {
            this.repository = repository;
            this.mapper = mapper;
            this.sse = sse;
        }

        public async Task<List<FriendResponse>> GetFriendsAsync(string requesterId) {
            var friendList = await repository.GetFriendsAsync(requesterId); 
            return mapper.Map<List<FriendResponse>>(friendList);
        }

        public async Task<List<GeoPosResponse>> GetFriendsGeoPosAsync(string requesterId) {
            var friendsGeoPos = await repository.GetFriendsGeoPosAsync(requesterId);
            return mapper.Map<List<GeoPosResponse>>(friendsGeoPos);
        }

        public async Task<GeoPosResponse> UpdateGeoPosAsync(GeoPosRequest request, string requesterId) {
            var geoPos = await repository.GetGeoPosByUserIdAsync(requesterId);
            if (geoPos == null) {
                geoPos = mapper.Map<GeoPos>(request);
                geoPos.user_id = Guid.Parse(requesterId);
                geoPos = await repository.CreateGeoPosAsync(geoPos);
            } else {
                mapper.Map(request, geoPos);
                geoPos = await repository.UpdateGeoPosAsync(geoPos);
            }

            var response = mapper.Map<GeoPosResponse>(geoPos);
            await sse.PublishAsync(response);
            return response;
        }

        public async Task<List<SearchResponse>> SearchUsersByUsernameAsync(string username, string requesterId) {
            var findedUsers = await repository.SearchUsersByUsernameAsync(username);
            var searchingUser = findedUsers.FirstOrDefault(u => u.id == Guid.Parse(requesterId));
            if (searchingUser != null) {
                findedUsers.Remove(searchingUser);
            }

            return mapper.Map<List<SearchResponse>>(findedUsers);
        }

        public async Task<FriendResponse> CreateFriendAsync(CreateFriendRequest request, string requesterId) {
            var invitedUser = await repository.ValidateUserIdAsync(request.user_id_receiver);
            if (invitedUser == null) {
                throw new NotFoundException("Пользователь не найден");
            }

            if (invitedUser.id == Guid.Parse(requesterId)) {
                throw new InvalidActionException("Невозможно пригласить самого себя");
            }

            // если запрос уже существует
            var friendRequest = await repository.GetFriendByUserIdsAsync(requesterId, request.user_id_receiver);
            if (friendRequest != null) {
                // если запрос был ранее отклонен
                if (friendRequest.status == (int)InviteStatusesEnum.Rejected) {
                    // конвертируем в запрос на обновление
                    var updateRequest = mapper.Map<UpdateFriendRequest>(request);
                    updateRequest.id = friendRequest.id.ToString();
                    updateRequest.status = (int)InviteStatusesEnum.Send;
                    return await UpdateFriendAsync(updateRequest, requesterId);
                } else {
                    throw new ObjectExistException("Вы уже отправили запрос этому пользователю");
                }
            }

            var friend = mapper.Map<Friend>(request);
            friend.user_id_requester = Guid.Parse(requesterId);
            friend = await repository.CreateFriendAsync(friend);
            return mapper.Map<FriendResponse>(friend);
        }

        public async Task<FriendResponse> UpdateFriendAsync(UpdateFriendRequest request, string requesterId) {
            var friend = await repository.GetFriendByIdAsync(request.id);
            if (friend == null) {
                throw new NotFoundException("Запрос дружбы не найден");
            }

            // проверка статуса на существование
            if (!Enum.IsDefined(typeof(InviteStatusesEnum), request.status)) {
                throw new NotFoundException("Статус не определен");
            }

            Guid userId = Guid.Parse(requesterId);

            // если запрос сделал отправитель
            if (friend.user_id_requester == userId) {
                if (request.status == (int)InviteStatusesEnum.Accepted) {
                    throw new AccessDeniedException("Отправитель не может подтвердить запрос");
                }
            // если запрос делает получатель
            } else if (friend.user_id_receiver == userId) {
                // 
            // 403 всем остальным
            } else {
                throw new AccessDeniedException("");
            }

            mapper.Map(request, friend);
            friend = await repository.UpdateFriendAsync(friend);
            return mapper.Map<FriendResponse>(friend);
        }

        public async Task RemoveFriendAsync(RemoveFriendRequest request, string requesterId) {
            var friend = await repository.GetFriendByIdAsync(request.id);
            if (friend == null) {
                throw new NotFoundException("Запрос дружбы не найден");
            }
            
            // только создатель и получатель могут удалить запрос
            if (requesterId != friend.user_id_requester.ToString() && requesterId != friend.user_id_receiver.ToString()) {
                throw new AccessDeniedException("");
            }

            await repository.RemoveFriendAsync(friend);
        }
    }
}
