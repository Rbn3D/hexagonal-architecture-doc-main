# Testing Guide

This document provides comprehensive information about running tests for the Vehicle Rental Microservice.

## Test Structure

The project follows a clean architecture testing strategy with three distinct test categories:

### 1. Unit Tests (`test/unit/`)
- **Purpose**: Test business logic in isolation using mocks
- **Location**: `test/unit/GtMotive.Estimate.Microservice.UnitTests/`
- **Dependencies**: None (uses Moq for mocking)
- **Status**: ✅ All tests passing

### 2. Infrastructure Tests (`test/infrastructure/`)
- **Purpose**: Test HTTP endpoints and WebAPI integration
- **Location**: `test/infrastructure/GtMotive.Estimate.Microservice.InfrastructureTests/`
- **Dependencies**: None (uses WebApplicationFactory with test configuration)
- **Status**: ❌ Currently failing due to Azure Key Vault configuration issue

### 3. Functional Tests (`test/functional/`)
- **Purpose**: End-to-end tests with real database interactions
- **Location**: `test/functional/GtMotive.Estimate.Microservice.FunctionalTests/`
- **Dependencies**: MongoDB instance required
- **Status**: ❌ Failing due to missing MongoDB connection

## Running Tests

### Prerequisites

1. **.NET 9.0 SDK** installed
2. **Docker** (for MongoDB dependencies)

### Quick Start - Automated Test Runner 🚀

**The easiest way to run all tests with proper setup:**

#### Windows (PowerShell/CMD)
```cmd
# Run all tests (Unit tests + Docker for Infrastructure/Functional)
.\run-tests.cmd

# Or directly with PowerShell
.\run-tests.ps1

# Show detailed output
.\run-tests.cmd --verbose

# Don't cleanup MongoDB after tests
.\run-tests.cmd --no-cleanup
```

#### Linux/macOS (Bash)
```bash
# Run all tests (Unit tests + Docker for Infrastructure/Functional)
./run-tests.sh

# Show detailed output
./run-tests.sh --verbose

# Don't cleanup MongoDB after tests
./run-tests.sh --no-cleanup
```

### Manual Test Execution

#### Running Unit Tests Only
```bash
dotnet test test/unit/GtMotive.Estimate.Microservice.UnitTests/
```

#### Running All Tests (requires setup)
```bash
dotnet test
```

## Test Dependencies Setup

### Option 1: Docker Compose (Recommended)

Start MongoDB for functional tests:
```bash
# Start only MongoDB for tests
docker-compose up mongodb -d

# Or start test-specific MongoDB on different port
docker-compose up mongodb-test -d
```

### Option 2: Local MongoDB Installation

1. Install MongoDB locally
2. Start MongoDB service on `localhost:27017`
3. Create database: `vehiclerental_test`

### Option 3: MongoDB Cloud/Atlas

Update connection string in test configuration files:
- `test/functional/GtMotive.Estimate.Microservice.FunctionalTests/appsettings.json`

## Current Test Issues

### Infrastructure Tests Issue

**Problem**: Tests fail with `UriFormatException: Invalid URI: The hostname could not be parsed`

**Root Cause**: Program.cs tries to access Azure Key Vault configuration even in test environment

**Workaround**: Infrastructure tests have been configured with test authentication handlers, but the KeyVault configuration issue in Program.cs needs to be resolved

**Fix Required**: Modify Program.cs to properly handle test/development environments without KeyVault

### Functional Tests Issue

**Problem**: `SocketException (10061): Connection refused` when connecting to MongoDB

**Root Cause**: No MongoDB instance running on `localhost:27017`

**Solution**: Start MongoDB using Docker Compose:
```bash
docker-compose up mongodb -d
```

## Test Configuration Files

### Unit Tests
- Project: `GtMotive.Estimate.Microservice.UnitTests.csproj`
- No external dependencies required
- Uses Moq 4.16.0 for mocking

### Infrastructure Tests
- Project: `GtMotive.Estimate.Microservice.InfrastructureTests.csproj`
- Uses `Microsoft.AspNetCore.Mvc.Testing` for WebApplicationFactory
- Custom test authentication handlers bypass real authentication

### Functional Tests
- Project: `GtMotive.Estimate.Microservice.FunctionalTests.csproj`
- Configuration: `appsettings.json`
- MongoDB Connection: `mongodb://localhost:27017/vehiclerental_test`

## Expected Test Results (When Fixed)

### Unit Tests: ✅ 4/4 PASSING
- `CreateVehicleUseCase` tests with various validation scenarios
- Business rule enforcement (max 5 years vehicle age)
- Null validation and edge cases

### Infrastructure Tests: 🔄 5/5 SHOULD PASS (after KeyVault fix)
- HTTP endpoint accessibility
- Authentication/authorization behavior  
- Request/response validation
- JSON parsing error handling

### Functional Tests: 🔄 2/2 SHOULD PASS (with MongoDB)
- Complete vehicle rental workflow
- Business rules enforcement at database level
- End-to-end integration scenarios

## Debugging Tests

### Enable Detailed Logging
```bash
dotnet test --verbosity detailed
```

### Filter Specific Tests
```bash
# Run only unit tests
dotnet test --filter "FullyQualifiedName~UnitTests"

# Run specific test method
dotnet test --filter "FullyQualifiedName~CreateVehicleWithValidVehicleShouldCreateVehicleSuccessfully"
```

### Test Dependencies Summary

| Test Type | Docker Required | MongoDB Required | Dependencies |
|-----------|----------------|------------------|--------------|
| **Unit Tests** | ❌ No | ❌ No | None (uses Moq mocks) |
| **Infrastructure Tests** | ✅ Yes | ✅ Yes | MongoDB for WebApplicationFactory integration |
| **Functional Tests** | ✅ Yes | ✅ Yes | MongoDB for end-to-end database testing |

**Important**: Both Infrastructure and Functional tests require MongoDB via Docker. The test runner scripts automatically handle Docker setup and teardown.

### Common Issues

1. **MongoDB Connection Issues**
   - Verify MongoDB is running: `docker ps | grep mongo`
   - Check connection string in test configuration
   - Ensure correct port (27017 for main, 27018 for test instance)

2. **Build/Compilation Issues**
   - All StyleCop and code analysis rules must pass
   - TreatWarningsAsErrors=true is enforced
   - Use `dotnet build` to check for compilation issues first

3. **Authentication Issues in Infrastructure Tests**
   - Tests use custom `TestAuthenticationHandler`
   - Should return 401 Unauthorized as expected behavior
   - No real JWT tokens required for these specific tests

## Contributing to Tests

When adding new tests:

1. Follow the existing pattern for each test type
2. Ensure all StyleCop rules are followed
3. Add proper documentation comments
4. Update this guide if new dependencies are introduced
5. Verify tests pass in clean environment

## Docker Commands Reference

```bash
# Start MongoDB for tests
docker-compose up mongodb -d

# Start test MongoDB instance
docker-compose up mongodb-test -d

# Stop all services
docker-compose down

# Clean up volumes (removes data)
docker-compose down -v

# View logs
docker-compose logs mongodb
```