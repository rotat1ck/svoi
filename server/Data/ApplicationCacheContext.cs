using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace Svoi.API.Data {
    public class ApplicationCacheContext {
        IDistributedCache cache;

        public ApplicationCacheContext(IDistributedCache cache) {
            this.cache = cache;
        }

        public async Task<T?> GetAsync<T>(string key) {
            var cached = await cache.GetAsync(key);
            if (cached == null || cached.Length == 0) {
                return default;
            }
            return JsonSerializer.Deserialize<T>(cached);
        }


        public async Task SetAsync<T>(string key, T value) {
            var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(value);
            await cache.SetAsync(key, jsonBytes);
        }
    }
}
