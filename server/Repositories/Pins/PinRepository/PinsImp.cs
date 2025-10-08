using Svoi.API.Data;
using Svoi.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Svoi.API.Repositories.Pins.PinRepository {
    public partial class PinRepository : IPinRepository {
        private readonly ApplicationDbContext context;

        public PinRepository(ApplicationDbContext context) {
            this.context = context;
        }

        public async Task<List<Pin>> GetPinsAsync(string requesterId) {
            Guid userId = Guid.Parse(requesterId);

            var userPins = await context.Pins.Where(p => p.owner_user_id == userId).ToListAsync();

            return userPins.Concat(await GetSharedPinsAsync(requesterId)).ToList();
        }

        public async Task<Pin?> GetPinByIdAsync(string pinId) {
            Guid id = Guid.Parse(pinId);
            var pin = await context.Pins.FirstOrDefaultAsync(p => p.id == id);
            return pin;
        }

        public async Task<Pin> CreatePinAsync(Pin shared) {
            context.Pins.Add(shared);
            await context.SaveChangesAsync();
            return shared;
        }

        public async Task<Pin> UpdatePinAsync(Pin shared) {
            shared.updated_at = DateTime.UtcNow;
            context.Pins.Update(shared);
            await context.SaveChangesAsync();
            return shared;
        }

        public async Task RemovePinAsync(Pin shared) {
            context.Pins.Remove(shared);
            await context.SaveChangesAsync();
        }
    }
}
