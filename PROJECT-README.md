# Vehicle Rental Microservice

A vehicle rental microservice implementation following hexagonal architecture principles with .NET 9.0.

## Overview

This microservice allows managing a vehicle rental fleet with the following capabilities:

- **Create vehicles** for the fleet (with 5-year age restriction)
- **List available vehicles** in the fleet
- **Rent vehicles** (one vehicle per person restriction)
- **Return vehicles**

## Business Rules

- Fleet does not allow vehicles older than 5 years from manufacturing date
- A person cannot rent more than one vehicle at a time
- Only available vehicles can be rented

## Architecture

The project follows hexagonal architecture (ports and adapters) with these layers:

- **Domain**: Core business entities and rules
- **ApplicationCore**: Use cases and business logic orchestration
- **Infrastructure**: External adapters (database, logging, etc.)
- **Api**: REST API controllers and presenters
- **Host**: Application bootstrap and configuration

## Technologies

- .NET 9.0
- ASP.NET Core Web API
- MongoDB for data persistence
- Docker & Docker Compose for containerization
- Swagger/OpenAPI for documentation
- Serilog for logging

## Running Locally

### Prerequisites

- Docker and Docker Compose
- OR .NET 9.0 SDK and MongoDB

### Option 1: Docker Compose (Recommended)

1. Clone the repository
2. Run the application:

```bash
docker-compose up --build
```

This will start:
- MongoDB on port 27017
- API on port 5000

### Option 2: Local Development

1. Start MongoDB locally
2. Update connection string in `appsettings.Development.json`
3. Run the application:

```bash
dotnet run --project src/GtMotive.Estimate.Microservice.Host
```

## API Endpoints

The API is documented with Swagger and available at:
- Local: `http://localhost:5000/swagger`
- Docker: `http://localhost:5000/swagger`

### Main Endpoints

- `POST /api/vehicles` - Create a new vehicle
- `GET /api/vehicles` - List available vehicles  
- `POST /api/vehicles/rent` - Rent a vehicle
- `POST /api/vehicles/return` - Return a rented vehicle

## Sample Requests

### Create Vehicle
```json
POST /api/vehicles
{
  "brand": "Toyota",
  "model": "Corolla", 
  "manufacturedAt": "2022-01-15T00:00:00Z"
}
```

### Rent Vehicle
```json
POST /api/vehicles/rent
{
  "vehicleId": "vehicle-001",
  "personId": "person-123"
}
```

### Return Vehicle
```json
POST /api/vehicles/return
{
  "vehicleId": "vehicle-001"
}
```

## Testing

The project includes comprehensive test coverage following clean architecture principles. See [TESTING.md](TESTING.md) for detailed information.

### Test Results Summary

| Test Type | Status | Count | Dependencies |
|-----------|--------|-------|--------------|
| **Unit Tests** | ✅ **4/4 PASSING** | 4 | None (uses Moq) |
| **Infrastructure Tests** | ❌ 0/5 passing | 5 | MongoDB + KeyVault config issue |
| **Functional Tests** | ❌ 0/2 passing | 2 | MongoDB required |

### Quick Test Commands

#### 🚀 Automated Test Runner (Recommended)
```bash
# Windows - Runs all tests with automatic Docker setup
.\run-tests.cmd

# Linux/macOS - Runs all tests with automatic Docker setup
./run-tests.sh

# Show detailed output
./run-tests.sh --verbose
```

#### Manual Commands
```bash
# Run passing unit tests only
dotnet test test/unit/GtMotive.Estimate.Microservice.UnitTests/

# Start MongoDB for functional tests
docker-compose up mongodb -d

# Run functional tests (after MongoDB is started)
dotnet test test/functional/GtMotive.Estimate.Microservice.FunctionalTests/

# Run all tests (requires MongoDB)
dotnet test
```

### Test Categories

#### ✅ Unit Tests
- **Purpose**: Test business logic in isolation
- **Coverage**: CreateVehicleUseCase validation, business rules
- **Status**: All tests pass - validates 5-year age limit, null validation, edge cases

#### ❌ Infrastructure Tests
- **Purpose**: Test HTTP endpoints and API integration  
- **Current Issue**: Azure KeyVault configuration causes URI parsing error
- **Note**: Tests are properly structured with WebApplicationFactory and test authentication handlers

#### ❌ Functional Tests  
- **Purpose**: End-to-end tests with real database
- **Current Issue**: Requires MongoDB connection on `localhost:27017`
- **Solution**: Run `docker-compose up mongodb -d` before testing

### Code Quality Status
✅ **Clean Compilation**: All projects compile with 0 errors and 0 warnings under strict settings:
- TreatWarningsAsErrors=true
- StyleCop.Analyzers enabled  
- SonarAnalyzer.CSharp enabled
- All code style and quality rules enforced

## Project Structure

```
src/
├── GtMotive.Estimate.Microservice.Domain/          # Domain entities and interfaces
├── GtMotive.Estimate.Microservice.ApplicationCore/ # Use cases and business logic
├── GtMotive.Estimate.Microservice.Infrastructure/  # Data access and external services
├── GtMotive.Estimate.Microservice.Api/            # Controllers and presenters
└── GtMotive.Estimate.Microservice.Host/           # Application host

test/
├── unit/           # Unit tests
├── functional/     # Integration tests
└── infrastructure/ # API tests
```

## Development Notes

- The application uses MongoDB for persistence
- Authentication is configured but may need adjustment for your identity provider
- Logging uses Serilog with console output in development
- The project follows clean architecture principles with dependency inversion