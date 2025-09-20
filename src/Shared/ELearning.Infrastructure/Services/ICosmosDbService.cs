using System.Collections.Generic;
using System.Threading.Tasks;

namespace ELearning.Infrastructure.Services
{
    public interface ICosmosDbService
    {
        Task<T?> GetItemAsync<T>(string id, string partitionKey, string containerName);
        Task<IEnumerable<T>> GetItemsAsync<T>(string queryString, string containerName);
        Task<T> AddItemAsync<T>(T item, string partitionKey, string containerName);
        Task UpdateItemAsync<T>(string id, T item, string containerName, string partitionKey);
        Task DeleteItemAsync(string id, string partitionKey, string containerName);
    }
}
