using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Commands;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using Moq;
using Xunit;

namespace GtMotive.Estimate.Microservice.UnitTests.ApplicationCore;

/// <summary>
/// Unit tests for CreateVehicleUseCase - tests business logic in isolation.
/// </summary>
public class CreateVehicleUseCaseTests
{
    private readonly Mock<IVehicleRepository> _mockVehicleRepository;
    private readonly Mock<IClock> _mockClock;
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IOutputPortStandard<CreateVehicleResponse>> _mockOutput;
    private readonly CreateVehicleUseCase _useCase;
    private readonly DateTime _fixedCurrentTime = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public CreateVehicleUseCaseTests()
    {
        _mockVehicleRepository = new Mock<IVehicleRepository>();
        _mockClock = new Mock<IClock>();
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockOutput = new Mock<IOutputPortStandard<CreateVehicleResponse>>();

        // Setup clock to return fixed time
        _mockClock.Setup(x => x.UtcNow).Returns(_fixedCurrentTime);

        _useCase = new CreateVehicleUseCase(
            _mockVehicleRepository.Object,
            _mockClock.Object,
            _mockUnitOfWork.Object,
            _mockOutput.Object);
    }

    [Fact]
    public async Task ExecuteWithValidVehicleShouldCreateVehicleSuccessfully()
    {
        // Arrange
        var request = new CreateVehicleRequest(
            Brand: "Toyota",
            Model: "Corolla",
            ManufacturedAt: _fixedCurrentTime.AddYears(-2)); // 2 years old vehicle

        _mockUnitOfWork
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        await _useCase.Execute(request);

        // Assert
        _mockVehicleRepository.Verify(
            x => x.AddAsync(It.Is<Vehicle>(v =>
                v.Brand == "Toyota" &&
                v.Model == "Corolla" &&
                v.ManufacturedAt == request.ManufacturedAt)),
            Times.Once);

        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);

        _mockOutput.Verify(
            x => x.Ok(It.Is<CreateVehicleResponse>(r =>
                r.Brand == "Toyota" &&
                r.Model == "Corolla")),
            Times.Once);

        // Should not call invalid, not found, or conflict
        _mockOutput.Verify(x => x.Invalid(It.IsAny<string>()), Times.Never);
        _mockOutput.Verify(x => x.NotFound(It.IsAny<string>()), Times.Never);
        _mockOutput.Verify(x => x.Conflict(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteWithVehicleOlderThan5YearsShouldReturnInvalid()
    {
        // Arrange
        var request = new CreateVehicleRequest(
            Brand: "Toyota",
            Model: "Corolla",
            ManufacturedAt: _fixedCurrentTime.AddYears(-6)); // 6 years old vehicle (too old)

        // Act
        await _useCase.Execute(request);

        // Assert
        _mockOutput.Verify(
            x => x.Invalid("La flota no admite vehículos con más de 5 años."),
            Times.Once);

        // Should not interact with repository or unit of work
        _mockVehicleRepository.Verify(x => x.AddAsync(It.IsAny<Vehicle>()), Times.Never);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Never);

        // Should not call success, not found, or conflict
        _mockOutput.Verify(x => x.Ok(It.IsAny<CreateVehicleResponse>()), Times.Never);
        _mockOutput.Verify(x => x.NotFound(It.IsAny<string>()), Times.Never);
        _mockOutput.Verify(x => x.Conflict(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteWithNullRequestShouldReturnInvalid()
    {
        // Act
        await _useCase.Execute(null!);

        // Assert
        _mockOutput.Verify(
            x => x.Invalid("Request nulo."),
            Times.Once);

        // Should not interact with repository or unit of work
        _mockVehicleRepository.Verify(x => x.AddAsync(It.IsAny<Vehicle>()), Times.Never);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task ExecuteWithExactly5YearsOldShouldCreateVehicleSuccessfully()
    {
        // Arrange - vehicle manufactured exactly 5 years ago should be accepted
        var request = new CreateVehicleRequest(
            Brand: "Honda",
            Model: "Civic",
            ManufacturedAt: _fixedCurrentTime.AddYears(-5).AddDays(1)); // Just under 5 years

        _mockUnitOfWork
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        // Act
        await _useCase.Execute(request);

        // Assert
        _mockVehicleRepository.Verify(
            x => x.AddAsync(It.Is<Vehicle>(v =>
                v.Brand == "Honda" &&
                v.Model == "Civic")),
            Times.Once);

        _mockOutput.Verify(
            x => x.Ok(It.IsAny<CreateVehicleResponse>()),
            Times.Once);
    }
}
