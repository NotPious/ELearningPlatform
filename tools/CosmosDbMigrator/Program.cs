using Microsoft.Azure.Cosmos;

var containersToMigrate = new[]
{
    new { Name = "Users", PartitionKey = "/id" },
    new { Name = "Courses", PartitionKey = "/id" },
    new { Name = "Enrollments", PartitionKey = "/userId" },
    new { Name = "Orders", PartitionKey = "/userId" }
};

var connectionString = "AccountEndpoint=https://localhost:8081/;AccountKey=C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==";
var client = new CosmosClient(connectionString);

var sourceDb = client.GetDatabase("LearnerDb");
var destDbResponse = await client.CreateDatabaseIfNotExistsAsync("ELearningDb");
var destDb = destDbResponse.Database;

foreach (var containerInfo in containersToMigrate)
{
    var sourceContainer = sourceDb.GetContainer(containerInfo.Name);
    var destContainerResponse = await destDb.CreateContainerIfNotExistsAsync(containerInfo.Name, containerInfo.PartitionKey);
    var destContainer = destContainerResponse.Container;

    var query = sourceContainer.GetItemQueryIterator<dynamic>("SELECT * FROM c");
    int count = 0;

    while (query.HasMoreResults)
    {
        var response = await query.ReadNextAsync();
        foreach (var item in response)
        {
            var pkField = containerInfo.PartitionKey.TrimStart('/');
            var pkValue = item[pkField]?.ToString();
            await destContainer.UpsertItemAsync(item, new PartitionKey(pkValue));
            count++;
        }
    }

    Console.WriteLine($"✅ Migrated {count} items from {containerInfo.Name}.");
}
