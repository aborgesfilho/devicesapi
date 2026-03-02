# 🎯 Devices API

## A RESTful API built with .NET 9 and PostgreSQL for managing device resources.

This project was developed as a technical assessment and follows clean architecture principles, domain validation rules, automated database migrations, integration tests, and full containerization using Docker.

---

🚀 Tech Stack

- C# 13
- .NET 9
- ASP.NET Core Web API
- Entity Framework Core 9
- PostgreSQL 16
- Docker & Docker Compose
- xUnit (Integration Tests)
- Swagger / OpenAPI

---

📦 Device Domain

Each device contains:

| Property | Type | Description |
| :--- | :--- | :--- |
| Id | Guid	| Unique identifier |
| Name	| string	| Device name |
| Brand	| string	| Device brand |
| State	| enum	| Available, InUse, Inactive |
| CreationTime	| DateTime	| UTC creation timestamp |

---

📋 Supported Functionalities

- Create a new device
- Fully update an existing device
- Fetch a single device by ID
- Fetch all devices
- Fetch devices by brand
- Fetch devices by state
- Delete a device

---

🔒 Domain Validations

The following business rules are enforced:
- CreationTime cannot be updated.
- Name and Brand cannot be modified if the device is in use.
- Devices in InUse state cannot be deleted.

Violations return appropriate HTTP status codes (e.g., 409 Conflict).

---

🧱 Project Structure
```
DevicesApi/
│
├── docker-compose.yml
├── Dockerfile
├── DevicesApi.sln
│
├── src/
│   ├── Devices.Api
│   ├── Devices.Domain
│   ├── Devices.Infrastructure
│
└── tests/
    └── Devices.Tests
```
The solution follows a layered architecture:
- API Layer → Controllers & HTTP endpoints
- Domain Layer → Business rules & entities
- Infrastructure Layer → EF Core & database persistence
- Tests Layer → Integration tests using real PostgreSQL instance

---

# ▶️ Running the Application

### Requirements

Docker Desktop installed and running

### Start the application
```sh
docker compose up --build
```

The API will be available at:
```sh
http://localhost:8080/swagger
```

The PostgreSQL database runs in a container and is automatically initialized.

---

# Option 2 — Run Locally (.NET CLI)

## Requirements

- .NET 9 SDK
- PostgreSQL running locally

### 1. Restore dependencies
```sh
dotnet restore
```
### 2. Apply database migrations
```sh
dotnet ef database update \
  --project src/Devices.Infrastructure \
  --startup-project src/Devices.Api
```
### 3. Run the API
```sh
dotnet run --project src/Devices.Api
```
### Swagger UI:
```sh
https://localhost:5001/swagger
```
---

# 🧪 Running Tests

Integration tests use a real PostgreSQL instance and dynamically create isolated test databases.

Ensure Docker/PostgreSQL is running, then:
```sh
dotnet test
```
- Tests include:
- Device creation
- Fetching by ID
- Validation rules enforcement
- Deletion constraints
---

# 🐳 Docker Configuration

The solution includes:
- Multi-stage Dockerfile
- PostgreSQL container
- Health checks
- Automatic EF Core migration on startup
- Retry policy for transient database errors

To stop containers:
```sh
docker compose down
```
---

# 📡 API Endpoints

| Method | Endpoint                     | Description      |
| ------ | ---------------------------- | ---------------- |
| POST   | /api/devices                 | Create device    |
| GET    | /api/devices                 | Get all devices  |
| GET    | /api/devices/{id}            | Get device by ID |
| GET    | /api/devices?brand=Apple     | Filter by brand  |
| GET    | /api/devices?state=Available | Filter by state  |
| PUT    | /api/devices/{id}            | Update device    |
| DELETE | /api/devices/{id}            | Delete device    |

---

# 🧠 Design Decisions

- Clean separation of concerns (API / Domain / Infrastructure)
- Business rules encapsulated in service layer
- EF Core migrations used for schema management
- Automatic database migration on application startup
- Integration tests use real database instead of in-memory provider
- Dockerized environment for consistent execution

---

# 🔮 Possible Future Improvements

- Add FluentValidation for input validation
- Implement PATCH endpoint using JSON Patch
- Add pagination to list endpoints
- Add logging abstraction (Serilog)
- Add structured error response model
- Introduce CQRS pattern for scalability
- Add authentication and authorization
- Add health endpoint (/health)
- Add CI pipeline

---

# 📄 Notes

- The project does not contain any references to external brands.
- The solution compiles and runs successfully.
- The project is delivered as a Git repository.
- The solution follows modern .NET development best practices.

---

# Author

Antonio Borges
