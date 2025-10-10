using AutoMapper;
using Svoi.API.DTO.Requests.Pins;
using Svoi.API.DTO.Responses.Pins;
using Svoi.API.Exceptions;
using Svoi.API.Models;
using Svoi.API.Repositories.Friends;
using Svoi.API.Repositories.Pins;

namespace Svoi.API.Services.Pins.PinService {
    public partial class PinService : IPinService {
        private readonly IPinRepository repository;
        private readonly IMapper mapper;
        private readonly IFriendRepository friendRepository;

        public PinService(IPinRepository repository, IMapper mapper, IFriendRepository friendRepository) {
            this.repository = repository;
            this.mapper = mapper;
            this.friendRepository = friendRepository;
        }

        public async Task<List<PinResponse>> GetPinsAsync(string requesterId) {
            var pins = await repository.GetPinsAsync(requesterId);
            return mapper.Map<List<PinResponse>>(pins);
        }

        public async Task<PinResponse> CreatePinAsync(CreatePinRequest request, string requesterId) {
            var pin = mapper.Map<Pin>(request);
            pin.owner_user_id = Guid.Parse(requesterId);
            pin = await repository.CreatePinAsync(pin);
            return mapper.Map<PinResponse>(pin);
        }
        public async Task<PinResponse> UpdatePinAsync(UpdatePinRequest request, string requesterId) {
            var pin = await repository.GetPinByIdAsync(request.id.ToString());
            if (pin == null) {
                throw new NotFoundException("Пин не найден");
            }

            Guid userId = Guid.Parse(requesterId);
            if (pin.owner_user_id != userId) {
                throw new AccessDeniedException("");
            }

            mapper.Map(request, pin);
            pin = await repository.UpdatePinAsync(pin);
            return mapper.Map<PinResponse>(pin);
        }
        public async Task RemovePinAsync(RemovePinRequest request, string requesterId) {
            var pin = await repository.GetPinByIdAsync(request.id.ToString());
            if (pin == null) {
                throw new NotFoundException("Пин не найден");
            }

            Guid userId = Guid.Parse(requesterId);
            if (pin.owner_user_id != userId) {
                throw new AccessDeniedException("");
            }

            await repository.RemovePinAsync(pin);
        }
    }
}
