using StackExchange.Redis;
using System.Text.Json;

namespace Swagger.Services
{
    public class CacheService
    {
        private readonly IDatabase _cache;

        public CacheService(IConnectionMultiplexer redis)
        {
            _cache = redis.GetDatabase();
        }

        // Guarda con expiración de 1 hora
        public async Task SetWithExpirationAsync<T>(string key, T value)
        {
            var json = JsonSerializer.Serialize(value);
            await _cache.StringSetAsync(key, json, TimeSpan.FromHours(1));
        }

        // Guarda con expiración de 3 horas
        public async Task SetWithExpiration3HoursAsync<T>(string key, T value)
        {
            var json = JsonSerializer.Serialize(value);
            await _cache.StringSetAsync(key, json, TimeSpan.FromHours(3));
        }

        // Guarda sin expiración
        public async Task SetWithoutExpirationAsync<T>(string key, T value)
        {
            var json = JsonSerializer.Serialize(value);
            await _cache.StringSetAsync(key, json);
        }

        // Obtiene datos de la caché
        public async Task<T?> GetAsync<T>(string key)
        {
            var json = await _cache.StringGetAsync(key);
            if (json.IsNullOrEmpty)
                return default;
            return JsonSerializer.Deserialize<T>(json!);
        }

        // Elimina una clave de la caché
        public async Task RemoveAsync(string key)
        {
            await _cache.KeyDeleteAsync(key);
        }
    }
}