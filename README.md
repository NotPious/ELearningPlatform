# E-Learning Platform

A microservices-based e-learning platform built with .NET Core APIs and React frontend, deployed on Azure.

## Architecture

### Backend Services
- **Authentication.API** (Port 5001) - User authentication and JWT token management
- **Learner.API** (Port 5002) - Course enrollment and learner data management  
- **Order.API** (Port 5003) - Order processing and enrollment creation

### Frontend
- **React App** - TypeScript-based SPA with authentication and course management

### Database
- **Azure Cosmos DB** - NoSQL database with containers for Users, Courses, Enrollments, and Orders

## Getting Started

### Prerequisites
- .NET 9 SDK
- Node.js 18+
- Azure Account (free tier)
- Visual Studio Code

### Local Development Setup

1. **Clone and setup the repository:**
   ```bash
   git clone <your-repo-url>
   cd ELearningPlatform
   ```

2. **Restore .NET dependencies:**
   ```bash
   dotnet restore
   ```

3. **Setup React app:**
   ```bash
   cd src/Frontend/
   npm install
   cd ../../../
   ```

4. **Configure Azure Cosmos DB:**
   - Create a Cosmos DB account in Azure
   - Create database: `ELearningDb`
   - Create containers:
     - `Users` (partition key: `/id`)
     - `Courses` (partition key: `/id`) 
     - `Enrollments` (partition key: `/userId`)
     - `Orders` (partition key: `/userId`)

5. **Update connection strings:**
   - Update `appsettings.json` in each API project with your Cosmos DB connection string
   - Update JWT secret in configuration

6. **Seed sample data** (optional):
   Add some sample courses to your Cosmos DB `Courses` container:
   ```json
   {
     "id": "course-1",
     "title": "Introduction to React",
     "description": "Learn the basics of React development",
     "price": 99.99,
     "instructor": "John Doe",
     "durationHours": 20,
     "isActive": true
   }
   ```

### Running the Application

1. **Start the APIs:**
   ```bash
   # Terminal 1 - Authentication API
   cd src/Services/Authentication.API
   dotnet run --urls="https://localhost:5001"

   # Terminal 2 - Learner API  
   cd src/Services/Learner.API
   dotnet run --urls="https://localhost:5002"

   # Terminal 3 - Order API
   cd src/Services/Order.API  
   dotnet run --urls="https://localhost:5003"
   ```

2. **Start the React app:**
   ```bash
   # Terminal 4
   cd src/Frontend/elearning-react-app
   npm start
   ```

3. **Access the application:**
   - Frontend: http://localhost:3000
   - API Documentation: 
     - Auth API: https://localhost:5001/swagger
     - Learner API: https://localhost:5002/swagger
     - Order API: https://localhost:5003/swagger

## Deployment to Azure

### Azure Resources Needed
- App Service Plan (Free tier)
- 4 Web Apps (3 APIs + 1 React app)
- Cosmos DB Account (Free tier)
- Service Bus Namespace (Basic tier - optional)

### Deployment Steps

1. **Create Azure resources:**
   ```bash
   # Login to Azure
   az login

   # Create resource group
   az group create --name elearning-rg --location eastus

   # Create Cosmos DB
   az cosmosdb create --name elearning-cosmosdb --resource-group elearning-rg --kind GlobalDocumentDB --enable-free-tier true

   # Create App Service Plan
   az appservice plan create --name elearning-plan --resource-group elearning-rg --sku F1 --is-linux

   # Create Web Apps
   az webapp create --resource-group elearning-rg --plan elearning-plan --name elearning-auth-api --runtime "DOTNETCORE|8.0"
   az webapp create --resource-group elearning-rg --plan elearning-plan --name elearning-learner-api --runtime "DOTNETCORE|8.0"
   az webapp create --resource-group elearning-rg --plan elearning-plan --name elearning-order-api --runtime "DOTNETCORE|8.0"
   az webapp create --resource-group elearning-rg --plan elearning-plan --name elearning-frontend --runtime "NODE|18-lts"
   ```

2. **Configure application settings** in Azure Portal for each Web App:
   - `CosmosDb:ConnectionString`
   - `CosmosDb:DatabaseName` 
   - `JwtSecret`

3. **Deploy using VS Code Azure Extension** or set up CI/CD with GitHub Actions.

## API Endpoints

### Authentication API
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration

### Learner API  
- `GET /api/learner/enrollments` - Get user's enrolled courses
- `GET /api/learner/courses/available` - Get available courses for enrollment
- `GET /api/learner/courses/{id}` - Get course details

### Order API
- `POST /api/order/create` - Create new course enrollment order
- `GET /api/order/history` - Get user's order history

## Features

- User authentication with JWT tokens
- Course catalog browsing
- Course enrollment/purchase
- Enrolled courses management
- Responsive React UI with Tailwind CSS
- Microservices architecture with isolated data stores
- Azure Cosmos DB for scalable NoSQL storage

## Technology Stack

- **Backend:** .NET 9, ASP.NET Core Web API, Azure Cosmos DB
- **Frontend:** React 18, TypeScript, Tailwind CSS
- **Authentication:** JWT Bearer tokens
- **Cloud:** Microsoft Azure (App Service, Cosmos DB)
- **Architecture:** Microservices with RESTful APIs

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request
