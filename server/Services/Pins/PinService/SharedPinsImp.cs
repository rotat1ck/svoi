using Svoi.API.DTO.Requests.Pins;
using Svoi.API.DTO.Responses.Pins;
using Svoi.API.Exceptions;
using Svoi.API.Models;

namespace Svoi.API.Services.Pins.PinService {
    public partial class PinService : IPinService {
        public async Task<List<SharedPinResponse>> GetSharingPinsAsync(string requesterId) {
            var sharingPins = await repository.GetSharingPinsAsync(requesterId);
            return mapper.Map<List<SharedPinResponse>>(sharingPins);
        }

        public async Task<SharedPinResponse> CreateSharedPinAsync(CreateSharedPinRequest request, string requesterId) {
            var pin = await repository.GetPinByIdAsync(request.pin_id.ToString());
            if (pin == null) {
                throw new NotFoundException("Пин не найден");
            }
            Guid userId = Guid.Parse(requesterId);

            // проверка существования пользователя
            if (await repository.ValidateUserIdAsync(request.user_id.ToString()) == null) {
                throw new NotFoundException("Пользователь не найден");
            }

            // расшарить пин можно только друзьям
            if (await friendRepository.GetFriendByUserIdsAsync(request.user_id, requesterId) == null) {
                throw new InvalidActionException("Поделиться можно только с друзьями");
            }

            // только владелец пина может расшарить
            if (pin.owner_user_id != userId) {
                throw new AccessDeniedException("");
            }

            // проверка существования связи
            var sharedPins = await repository.GetSharingPinsAsync(requesterId);
            var existingSharing = sharedPins.FirstOrDefault(p =>
                p.user_id == Guid.Parse(request.user_id) &&
                p.pin_id == Guid.Parse(request.pin_id)
            );
            if (existingSharing != null) {
                throw new ObjectExistException("Вы уже поделились пином с этим пользователем");
            }

            // расшарить пин себе нельзя
            if (request.user_id == requesterId) {
                throw new InvalidActionException("Невозможно поделиться самим с собой");
            }

            var shared = mapper.Map<SharedPin>(request);
            shared = await repository.CreateSharedPinAsync(shared);
            return mapper.Map<SharedPinResponse>(shared);
        }

        public async Task RemoveSharedPinAsync(RemoveSharedPinRequest request, string requesterId) {
            var shared = await repository.GetSharedPinByIdAsync(request.id.ToString());
            if (shared == null) {
                throw new NotFoundException("");
            }

            var pin = await repository.GetPinByIdAsync(shared.pin_id.ToString());
            if (pin == null) {
                throw new NotFoundException("Пин не найден");
            }

            // только владелец пина может удалить связь
            if (pin.owner_user_id != Guid.Parse(requesterId)) {
                throw new AccessDeniedException("");
            }

            await repository.RemoveSharedPinAsync(shared);
        }
    }
}
