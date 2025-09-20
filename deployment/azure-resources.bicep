targetScope = 'resourceGroup'

param location string = resourceGroup().location
param appNamePrefix string = 'elearning'

// Cosmos DB Account
resource cosmosAccount 'Microsoft.DocumentDB/databaseAccounts@2023-04-15' = {
  name: '${appNamePrefix}-cosmosdb'
  location: location
  properties: {
    databaseAccountOfferType: 'Standard'
    enableFreeTier: true
    consistencyPolicy: {
      defaultConsistencyLevel: 'Session'
    }
    locations: [
      {
        locationName: location
        failoverPriority: 0
      }
    ]
  }
}

// Cosmos DB Database
resource cosmosDatabase 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases@2023-04-15' = {
  parent: cosmosAccount
  name: 'ELearningDb'
  properties: {
    resource: {
      id: 'ELearningDb'
    }
  }
}

// Cosmos DB Containers
resource usersContainer 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2023-04-15' = {
  parent: cosmosDatabase
  name: 'Users'
  properties: {
    resource: {
      id: 'Users'
      partitionKey: {
        paths: ['/id']
        kind: 'Hash'
      }
    }
  }
}

resource coursesContainer 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2023-04-15' = {
  parent: cosmosDatabase
  name: 'Courses'
  properties: {
    resource: {
      id: 'Courses'
      partitionKey: {
        paths: ['/id']
        kind: 'Hash'
      }
    }
  }
}

resource enrollmentsContainer 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2023-04-15' = {
  parent: cosmosDatabase
  name: 'Enrollments'
  properties: {
    resource: {
      id: 'Enrollments'
      partitionKey: {
        paths: ['/userId']
        kind: 'Hash'
      }
    }
  }
}

resource ordersContainer 'Microsoft.DocumentDB/databaseAccounts/sqlDatabases/containers@2023-04-15' = {
  parent: cosmosDatabase
  name: 'Orders'
  properties: {
    resource: {
      id: 'Orders'
      partitionKey: {
        paths: ['/userId']
        kind: 'Hash'
      }
    }
  }
}

// App Service Plan
resource appServicePlan 'Microsoft.Web/serverfarms@2023-01-01' = {
  name: '${appNamePrefix}-plan'
  location: location
  sku: {
    name: 'F1'
    tier: 'Free'
  }
  properties: {
    reserved: true
  }
  kind: 'linux'
}

// Web Apps
resource authApi 'Microsoft.Web/sites@2023-01-01' = {
  name: '${appNamePrefix}-auth-api'
  location: location
  properties: {
    serverFarmId: appServicePlan.id
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|8.0'
      appSettings: [
        {
          name: 'ConnectionStrings__CosmosDb'
          value: cosmosAccount.listConnectionStrings().connectionStrings[0].connectionString
        }
        {
          name: 'CosmosDb__DatabaseName'
          value: 'ELearningDb'
        }
        {
          name: 'JwtSecret'
          value: 'your-super-secret-jwt-key-that-should-be-at-least-32-characters-long'
        }
      ]
    }
  }
}

resource learnerApi 'Microsoft.Web/sites@2023-01-01' = {
  name: '${appNamePrefix}-learner-api'
  location: location
  properties: {
    serverFarmId: appServicePlan.id
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|8.0'
      appSettings: [
        {
          name: 'ConnectionStrings__CosmosDb'
          value: cosmosAccount.listConnectionStrings().connectionStrings[0].connectionString
        }
        {
          name: 'CosmosDb__DatabaseName'
          value: 'ELearningDb'
        }
        {
          name: 'JwtSecret'
          value: 'your-super-secret-jwt-key-that-should-be-at-least-32-characters-long'
        }
      ]
    }
  }
}

resource orderApi 'Microsoft.Web/sites@2023-01-01' = {
  name: '${appNamePrefix}-order-api'
  location: location
  properties: {
    serverFarmId: appServicePlan.id
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|8.0'
      appSettings: [
        {
          name: 'ConnectionStrings__CosmosDb'
          value: cosmosAccount.listConnectionStrings().connectionStrings[0].connectionString
        }
        {
          name: 'CosmosDb__DatabaseName'
          value: 'ELearningDb'
        }
        {
          name: 'JwtSecret'
          value: 'your-super-secret-jwt-key-that-should-be-at-least-32-characters-long'
        }
      ]
    }
  }
}

resource frontend 'Microsoft.Web/sites@2023-01-01' = {
  name: '${appNamePrefix}-frontend'
  location: location
  properties: {
    serverFarmId: appServicePlan.id
    siteConfig: {
      linuxFxVersion: 'NODE|18-lts'
      appSettings: [
        {
          name: 'REACT_APP_AUTH_API_URL'
          value: 'https://${authApi.properties.defaultHostName}/api'
        }
        {
          name: 'REACT_APP_LEARNER_API_URL'
          value: 'https://${learnerApi.properties.defaultHostName}/api'
        }
        {
          name: 'REACT_APP_ORDER_API_URL'
          value: 'https://${orderApi.properties.defaultHostName}/api'
        }
      ]
    }
  }
}
