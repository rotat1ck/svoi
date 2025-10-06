using Svoi.API.DTO.Requests.Pins;
using Svoi.API.DTO.Responses.Pins;

namespace Svoi.API.Services.Pins {
    public interface IPinService {
        // ~
        Task<List<PinResponse>> GetPinsAsync(string requesterId);


        // CRUD
        Task<PinResponse> CreatePinAsync(CreatePinRequest request, string requesterId);
        Task<PinResponse> UpdatePinAsync(UpdatePinRequest request, string requesterId);
        Task DeletePinAsync(RemovePinRequest request, string requesterId);
    }
}
