using Microsoft.Azure.Cosmos;

//var connectionString = "AccountEndpoint=https://localhost:8081/;AccountKey=C2y6yDjf5/R+ob0N8A7Cgv30VRDjEWEhLM+4QDU5zU0=";

var connectionString = "AccountEndpoint=https://localhost:8081/;AccountKey=C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==;";

var client = new CosmosClient(connectionString);

try
{
    var dbResponse = await client.CreateDatabaseIfNotExistsAsync("TestDb");
    Console.WriteLine($"✅ Database created: {dbResponse.Database.Id}");

    var containerResponse = await dbResponse.Database.CreateContainerIfNotExistsAsync("TestContainer", "/id");
    Console.WriteLine($"✅ Container created: {containerResponse.Container.Id}");
}
catch (CosmosException ex)
{
    Console.WriteLine($"❌ CosmosException: {ex.StatusCode} - {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"❌ General Exception: {ex.Message}");
}
