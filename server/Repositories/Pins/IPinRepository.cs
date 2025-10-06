using Svoi.API.Models;

namespace Svoi.API.Repositories.Pins {
    public interface IPinRepository {
        // ~
        Task<List<Pin>> GetPinsAsync(string requesterId);
        Task<Pin?> GetPinByIdAsync(string pinId);

        // CRUD
        Task<Pin> CreatePinAsync(Pin pin);
        Task<Pin> UpdatePinAsync(Pin pin);
        Task RemovePinAsync(Pin pin);
    }
}
