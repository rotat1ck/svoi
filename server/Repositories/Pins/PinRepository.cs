using Microsoft.EntityFrameworkCore;
using Svoi.API.Data;
using Svoi.API.Models;

namespace Svoi.API.Repositories.Pins {
    public class PinRepository : IPinRepository {
        private readonly ApplicationDbContext context;

        public PinRepository(ApplicationDbContext context) {
            this.context = context;
        }

        public async Task<List<Pin>> GetPinsAsync(string requesterId) {
            Guid userId = Guid.Parse(requesterId);
            var userPins =  await context.Pins.Where(p => p.owner_user_id == userId).ToListAsync();

            // сделать Concat расшаренных пинов юзеру
            return userPins;
        }

        public async Task<Pin?> GetPinByIdAsync(string pinId) {
            Guid id = Guid.Parse(pinId);
            var pin = await context.Pins.FirstOrDefaultAsync(p => p.id == id);
            return pin;
        }

        public async Task<Pin> CreatePinAsync(Pin pin) {
            context.Pins.Add(pin);
            await context.SaveChangesAsync();
            return pin;
        }

        public async Task<Pin> UpdatePinAsync(Pin pin) {
            pin.updated_at = DateTime.UtcNow;
            context.Pins.Update(pin);
            await context.SaveChangesAsync();
            return pin;
        }

        public async Task RemovePinAsync(Pin pin) {
            context.Pins.Remove(pin);
            await context.SaveChangesAsync();
        }
    }
}
