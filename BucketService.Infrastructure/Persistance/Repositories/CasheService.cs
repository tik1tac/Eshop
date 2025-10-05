
using System.Text.Json;

using BucketService.Core.Interfaces;
using BucketService.Core.Model;

using Microsoft.Extensions.Caching.Distributed;

namespace BucketService.Infrastructure.Persistance.Repositories;

public class CasheService : ICasheService
{
    private readonly IDistributedCache? _cache;
    public CasheService(IDistributedCache cache)
    {
        _cache = cache;
    }
    public async Task<Busket> GetCashBusket(string key)
    {
        var jsonData = await _cache.GetStringAsync(key);

        if (jsonData == null)
            return default(Busket);

        return JsonSerializer.Deserialize<Busket>(jsonData);
    }

    public async Task RemoveCasheData(string key) => await _cache.RemoveAsync(key);

    public async Task SetCasheData(string key, Busket busket, TimeSpan cacheDuration)
    {
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = cacheDuration,
            SlidingExpiration = cacheDuration
        };
        var jsonData = JsonSerializer.Serialize(busket);
        await _cache.SetStringAsync(key, jsonData, options);
    }
}
