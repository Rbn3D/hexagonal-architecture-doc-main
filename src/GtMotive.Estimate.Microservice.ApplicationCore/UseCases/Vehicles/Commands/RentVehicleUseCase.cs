using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Commands
{
    /// <summary>
    /// Use case for renting a vehicle. Ensures business rules are followed, such as vehicle availability,
    /// person eligibility, and vehicle age restrictions.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="RentVehicleUseCase"/> class.
    /// </remarks>
    /// <param name="vehicles">The vehicle repository.</param>
    /// <param name="rentals">The rental repository.</param>
    /// <param name="clock">The clock service for retrieving the current time.</param>
    /// <param name="uow">The unit of work for managing transactions.</param>
    /// <param name="output">The output port for sending responses.</param>
    public sealed class RentVehicleUseCase(
        IVehicleRepository vehicles,
        IRentalRepository rentals,
        IClock clock,
        IUnitOfWork uow,
        IOutputPortStandard<RentVehicleResponse> output) : IUseCase<RentVehicleRequest>
    {
        private readonly IVehicleRepository _vehicles = vehicles;
        private readonly IRentalRepository _rentals = rentals;
        private readonly IClock _clock = clock;
        private readonly IUnitOfWork _uow = uow;
        private readonly IOutputPortStandard<RentVehicleResponse> _output = output;

        /// <summary>
        /// Executes the use case to rent a vehicle.
        /// </summary>
        /// <param name="request">The request containing the vehicle and person details.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Execute(RentVehicleRequest request)
        {
            if (request is null)
            {
                _output.Invalid("Request nulo.");
                return;
            }

            var vehicle = await _vehicles.GetByIdAsync(request.VehicleId);
            if (vehicle == null)
            {
                _output.NotFound("Vehículo no existe.");
                return;
            }

            // Regla de antigüedad (seguridad por si un vehículo cambia de estado con el tiempo)
            if (vehicle.ManufacturedAt < _clock.UtcNow.Date.AddYears(-5))
            {
                _output.Invalid("Vehículo fuera de flota (>5 años).");
                return;
            }

            // Una persona no puede tener más de un alquiler activo
            if (await _rentals.ExistsActiveForPersonAsync(request.PersonId))
            {
                _output.Conflict("La persona ya tiene un alquiler activo.");
                return;
            }

            // El vehículo no puede estar alquilado
            var activeForVehicle = await _rentals.GetActiveByVehicleAsync(request.VehicleId);
            if (activeForVehicle != null)
            {
                _output.Conflict("El vehículo ya está alquilado.");
                return;
            }

            var rental = new Rental(Guid.NewGuid().ToString(), vehicle.Id, request.PersonId, _clock.UtcNow);
            await _rentals.AddAsync(rental);

            // Cambiar estado del vehículo a alquilado
            vehicle.Rent();
            await _vehicles.UpdateAsync(vehicle);

            await _uow.SaveChangesAsync();

            _output.Ok(new RentVehicleResponse(rental.Id, rental.VehicleId, rental.PersonId, rental.StartUtc));
        }
    }
}
