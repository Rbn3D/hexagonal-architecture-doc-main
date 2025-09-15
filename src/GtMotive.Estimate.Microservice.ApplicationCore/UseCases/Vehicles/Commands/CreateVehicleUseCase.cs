using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Commands
{
    /// <summary>
    /// Use case for creating a new vehicle.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CreateVehicleUseCase"/> class.
    /// </remarks>
    /// <param name="vehicles">The vehicle repository.</param>
    /// <param name="clock">The clock service to get the current time.</param>
    /// <param name="uow">The unit of work for managing transactions.</param>
    /// <param name="output">The output port for sending responses.</param>
    public sealed class CreateVehicleUseCase(
        IVehicleRepository vehicles,
        IClock clock,
        IUnitOfWork uow,
        IOutputPortStandard<CreateVehicleResponse> output) : IUseCase<CreateVehicleRequest>
    {
        private readonly IVehicleRepository _vehicles = vehicles;
        private readonly IClock _clock = clock;
        private readonly IUnitOfWork _uow = uow;
        private readonly IOutputPortStandard<CreateVehicleResponse> _output = output;

        /// <summary>
        /// Executes the use case to create a new vehicle.
        /// </summary>
        /// <param name="request">The request containing vehicle details.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Execute(CreateVehicleRequest request)
        {
            if (request is null)
            {
                _output.Invalid("Request nulo.");
                return;
            }

            // Regla: no admitir vehículos con más de 5 años
            var cutoff = _clock.UtcNow.Date.AddYears(-5);
            if (request.ManufacturedAt < cutoff)
            {
                _output.Invalid("La flota no admite vehículos con más de 5 años.");
                return;
            }

            // Crea la entidad (ajusta si tu constructor de Vehicle difiere)
            var vehicle = new Vehicle(
                id: Guid.NewGuid().ToString(),
                brand: request.Brand,
                model: request.Model,
                manufacturedAt: request.ManufacturedAt,
                clock: _clock);

            await _vehicles.AddAsync(vehicle);
            await _uow.SaveChangesAsync();

            _output.Ok(new CreateVehicleResponse(vehicle.Id, vehicle.Brand, vehicle.Model));
        }
    }
}
