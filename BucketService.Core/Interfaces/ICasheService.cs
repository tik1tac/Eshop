using BucketService.Core.Model;

namespace BucketService.Core.Interfaces;

public interface ICasheService
{
    Task<Busket> GetCashBusket(string key);
    Task SetCasheData(string key, Busket busket, TimeSpan cacheDuration);
    Task RemoveCasheData(string key);
}
