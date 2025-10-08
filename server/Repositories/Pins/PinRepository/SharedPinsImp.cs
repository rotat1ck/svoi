using Svoi.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Svoi.API.Repositories.Pins.PinRepository {
    public partial class PinRepository : IPinRepository {
        public async Task<List<Pin>> GetSharedPinsAsync(string requesterId) {
            Guid userId = Guid.Parse(requesterId);

            var shared = await context.SharedPins
                .Where(p => p.user_id == userId)
                .Select(p => p.pin_id)
                .ToListAsync();

            var pins = await context.Pins
                .Where(p => shared.Contains(p.id))
                .ToListAsync();

            return pins;
        }

        public async Task<List<SharedPin>> GetSharingPinsAsync(string requesterId) {
            Guid userId = Guid.Parse(requesterId);

            var userPins = await context.Pins
                .Where(p => p.owner_user_id == userId)
                .Select(p => p.id)
                .ToListAsync();

            var shared = await context.SharedPins
                .Where(p => userPins.Contains(p.pin_id))
                .ToListAsync();

            return shared;
        }

        public async Task<SharedPin?> GetSharedPinByIdAsync(string sharedId) {
            Guid guid = Guid.Parse(sharedId);

            var shared = await context.SharedPins.FirstOrDefaultAsync(p => p.id == guid);
            return shared;
        }

        public async Task<User?> ValidateUserIdAsync(string id) {
            Guid userId = Guid.Parse(id);
            return await context.Users.FirstOrDefaultAsync(u => u.id == userId);
        }

        public async Task<SharedPin> CreateSharedPinAsync(SharedPin shared) {
            context.SharedPins.Add(shared);
            await context.SaveChangesAsync();
            return shared;
        }


        public async Task RemoveSharedPinAsync(SharedPin shared) {
            context.SharedPins.Remove(shared);
            await context.SaveChangesAsync();
        }
    }
}
