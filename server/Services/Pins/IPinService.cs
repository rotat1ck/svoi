using Svoi.API.DTO.Requests.Pins;
using Svoi.API.DTO.Responses.Pins;

namespace Svoi.API.Services.Pins {
    public interface IPinService {
        /*
         * Pins
        */

        // ~
        Task<List<PinResponse>> GetPinsAsync(string requesterId);

        // CRUD
        Task<PinResponse> CreatePinAsync(CreatePinRequest request, string requesterId);
        Task<PinResponse> UpdatePinAsync(UpdatePinRequest request, string requesterId);
        Task RemovePinAsync(RemovePinRequest request, string requesterId);


        /*
         * SharedPins
        */

        // ~
        Task<List<SharedPinResponse>> GetSharingPinsAsync(string requesterId);

        //CRUD
        Task<SharedPinResponse> CreateSharedPinAsync(CreateSharedPinRequest request, string requesterId);
        Task RemoveSharedPinAsync(RemoveSharedPinRequest request, string requesterId);
    }
}
