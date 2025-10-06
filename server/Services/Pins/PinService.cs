using AutoMapper;
using Svoi.API.Models;
using Svoi.API.DTO.Requests.Pins;
using Svoi.API.DTO.Responses.Pins;
using Svoi.API.Repositories.Pins;
using Svoi.API.Exceptions;

namespace Svoi.API.Services.Pins {
    public class PinService : IPinService {
        private readonly IPinRepository repository;
        private readonly IMapper mapper;

        public PinService(IPinRepository repository, IMapper mapper) {
            this.repository = repository;
            this.mapper = mapper;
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
                throw new UnauthorizedAccessException();
            }

            mapper.Map(request, pin);
            pin = await repository.UpdatePinAsync(pin);
            return mapper.Map<PinResponse>(pin);
        }
        public async Task DeletePinAsync(RemovePinRequest request, string requesterId) {
            var pin = await repository.GetPinByIdAsync(request.id.ToString());
            if (pin == null) {
                throw new NotFoundException("Пин не найден");
            }

            Guid userId = Guid.Parse(requesterId);
            if (pin.owner_user_id != userId) {
                throw new UnauthorizedAccessException();
            }

            await repository.RemovePinAsync(pin);
        }
    }
}
