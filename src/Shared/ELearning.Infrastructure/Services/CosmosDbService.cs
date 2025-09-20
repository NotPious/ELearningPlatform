using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Cosmos;
using ELearning.Infrastructure.Services;

namespace ELearning.Infrastructure.Services
{
    public class CosmosDbService : ICosmosDbService
    {
        private readonly CosmosClient _cosmosClient;
        private readonly Database _database;

        public CosmosDbService(CosmosClient cosmosClient, string databaseName)
        {
            _cosmosClient = cosmosClient;
            _database = _cosmosClient.GetDatabase(databaseName);
        }

        public async Task<T?> GetItemAsync<T>(string id, string partitionKey, string containerName)
        {
            try
            {
                var container = _database.GetContainer(containerName);
                var response = await container.ReadItemAsync<T>(id, new PartitionKey(partitionKey));
                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return default(T);
            }
        }

        public async Task<IEnumerable<T>> GetItemsAsync<T>(string queryString, string containerName)
        {
            Console.WriteLine("GetItemsAsync called.");
            Console.WriteLine("Query string: " + queryString);
            Console.WriteLine("Container: " + containerName);

            try
            {
                var container = _database.GetContainer(containerName);
                var query = container.GetItemQueryIterator<T>(new QueryDefinition(queryString));
                var results = new List<T>();

                while (query.HasMoreResults)
                {
                    var response = await query.ReadNextAsync();
                    results.AddRange(response.ToList());
                }

                Console.WriteLine("Query succeeded. Items returned: " + results.Count);
                return results;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception in GetItemsAsync: " + ex.Message);
                Console.WriteLine("Stack trace: " + ex.StackTrace);
                throw;
            }
        }

        public async Task<T> AddItemAsync<T>(T item, string partitionKey, string containerName)
        {
            Console.WriteLine("AddItemAsync was called.");

            var container = _database.GetContainer(containerName);

            // 🔍 Log the serialized JSON to verify the 'id' field
            var json = System.Text.Json.JsonSerializer.Serialize(item);
            Console.WriteLine("Serialized JSON:");
            Console.WriteLine(json);
            Console.WriteLine("Partition Key Value: " + partitionKey);

            var response = await container.CreateItemAsync(item, new PartitionKey(partitionKey));
            return response.Resource;
        }

        public async Task UpdateItemAsync<T>(string id, T item, string containerName, string partitionKey)
        {
            var container = _database.GetContainer(containerName);
            await container.ReplaceItemAsync(item, id, new PartitionKey(partitionKey));
        }

        public async Task DeleteItemAsync(string id, string partitionKey, string containerName)
        {
            var container = _database.GetContainer(containerName);
            await container.DeleteItemAsync<object>(id, new PartitionKey(partitionKey));
        }
    }
}
