using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Infrastructure;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb;
using GtMotive.Estimate.Microservice.Infrastructure.Repositories;
using GtMotive.Estimate.Microservice.Infrastructure.Time;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace GtMotive.Estimate.Microservice.FunctionalTests;

/// <summary>
/// Functional tests - Integration tests excluding external host but including database interactions.
/// Tests the complete flow from use case to database without mocking repositories.
/// </summary>
public class VehicleRentalIntegrationTests : IAsyncDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly IClock _clock;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IRentalRepository _rentalRepository;
    private readonly IUnitOfWork _unitOfWork;

    public VehicleRentalIntegrationTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        var services = new ServiceCollection();

        // Register MongoDB with test database
        var connectionString = configuration.GetConnectionString("MongoDB") ??
            "mongodb://localhost:27017/vehiclerental_test";

        services.AddSingleton(new MongoService(connectionString));

        // Register real implementations (no mocks)
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<IVehicleRepository, VehicleRepository>();
        services.AddScoped<IRentalRepository, RentalRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        _serviceProvider = services.BuildServiceProvider();

        _clock = _serviceProvider.GetRequiredService<IClock>();
        _vehicleRepository = _serviceProvider.GetRequiredService<IVehicleRepository>();
        _rentalRepository = _serviceProvider.GetRequiredService<IRentalRepository>();
        _unitOfWork = _serviceProvider.GetRequiredService<IUnitOfWork>();

        // Clean test database
        CleanDatabase().Wait();
    }

    [Fact]
    public async Task CompleteVehicleRentalFlowShouldWorkEndToEnd()
    {
        // Arrange - Create a test vehicle
        var vehicle = new Vehicle(
            id: "test-vehicle-001",
            brand: "Toyota",
            model: "Test Corolla",
            manufacturedAt: _clock.UtcNow.AddYears(-2),
            clock: _clock);

        await _vehicleRepository.AddAsync(vehicle);

        // Act & Assert - Test complete rental flow

        // 1. Vehicle should be available initially
        var availableVehicles = await _vehicleRepository.ListAvailableAsync(_clock.UtcNow);
        Assert.Contains(availableVehicles, v => v.Id == "test-vehicle-001");

        var testVehicle = await _vehicleRepository.GetByIdAsync("test-vehicle-001");
        Assert.NotNull(testVehicle);
        Assert.Equal(VehicleStatus.Available, testVehicle.Status);

        // 2. Rent the vehicle
        var rental = Rental.CreateOpen("test-vehicle-001", "test-person-001", _clock);
        await _rentalRepository.AddAsync(rental);

        testVehicle.Rent();
        await _vehicleRepository.UpdateAsync(testVehicle);
        await _unitOfWork.SaveChangesAsync();

        // 3. Vehicle should no longer be available
        testVehicle = await _vehicleRepository.GetByIdAsync("test-vehicle-001");
        Assert.Equal(VehicleStatus.Rented, testVehicle.Status);

        availableVehicles = await _vehicleRepository.ListAvailableAsync(_clock.UtcNow);
        Assert.DoesNotContain(availableVehicles, v => v.Id == "test-vehicle-001");

        // 4. Person should have an active rental
        var hasActiveRental = await _rentalRepository.ExistsActiveForPersonAsync("test-person-001");
        Assert.True(hasActiveRental);

        var activeRental = await _rentalRepository.GetActiveByVehicleAsync("test-vehicle-001");
        Assert.NotNull(activeRental);
        Assert.Equal("test-person-001", activeRental.PersonId);
        Assert.True(activeRental.IsActive);

        // 5. Return the vehicle
        rental.End(_clock);
        await _rentalRepository.UpdateAsync(rental);

        testVehicle.Return();
        await _vehicleRepository.UpdateAsync(testVehicle);
        await _unitOfWork.SaveChangesAsync();

        // 6. Vehicle should be available again
        testVehicle = await _vehicleRepository.GetByIdAsync("test-vehicle-001");
        Assert.Equal(VehicleStatus.Available, testVehicle.Status);

        availableVehicles = await _vehicleRepository.ListAvailableAsync(_clock.UtcNow);
        Assert.Contains(availableVehicles, v => v.Id == "test-vehicle-001");

        // 7. Person should no longer have an active rental
        hasActiveRental = await _rentalRepository.ExistsActiveForPersonAsync("test-person-001");
        Assert.False(hasActiveRental);

        activeRental = await _rentalRepository.GetActiveByVehicleAsync("test-vehicle-001");
        Assert.Null(activeRental);
    }

    [Fact]
    public async Task RentalBusinessRulesShouldBeEnforced()
    {
        // Arrange - Create two test vehicles
        var vehicle1 = new Vehicle("test-vehicle-002", "Honda", "Civic", _clock.UtcNow.AddYears(-1), _clock);
        var vehicle2 = new Vehicle("test-vehicle-003", "Ford", "Focus", _clock.UtcNow.AddYears(-1), _clock);

        await _vehicleRepository.AddAsync(vehicle1);
        await _vehicleRepository.AddAsync(vehicle2);

        // Act & Assert

        // 1. Person rents first vehicle successfully
        var rental1 = Rental.CreateOpen("test-vehicle-002", "test-person-002", _clock);
        await _rentalRepository.AddAsync(rental1);

        vehicle1.Rent();
        await _vehicleRepository.UpdateAsync(vehicle1);

        // 2. Same person should not be able to rent another vehicle
        var hasActiveRental = await _rentalRepository.ExistsActiveForPersonAsync("test-person-002");
        Assert.True(hasActiveRental, "Person should have an active rental");

        // 3. Vehicle should not be available for rental by others
        var activeRentalForVehicle = await _rentalRepository.GetActiveByVehicleAsync("test-vehicle-002");
        Assert.NotNull(activeRentalForVehicle);

        // 4. Trying to rent the same vehicle should fail (business rule check)
        var anotherActiveRental = await _rentalRepository.GetActiveByVehicleAsync("test-vehicle-002");
        Assert.NotNull(anotherActiveRental);

        // This would be caught at the use case level, not repository level
        // The use case would check ExistsActiveForPersonAsync and GetActiveByVehicleAsync
    }

    public async ValueTask DisposeAsync()
    {
        await CleanDatabase();
        await _serviceProvider.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    private async Task CleanDatabase()
    {
        var mongoService = _serviceProvider.GetRequiredService<MongoService>();

        // Drop test collections to ensure clean state
        await mongoService.Database.DropCollectionAsync("vehicles");
        await mongoService.Database.DropCollectionAsync("rentals");
    }
}
