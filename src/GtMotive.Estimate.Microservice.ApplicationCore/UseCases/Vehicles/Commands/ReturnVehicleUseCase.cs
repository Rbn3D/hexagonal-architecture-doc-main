using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Commands
{
    /// <summary>
    /// Use case for returning a vehicle. Handles the process of marking a vehicle as returned and updating the associated rental.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="ReturnVehicleUseCase"/> class.
    /// </remarks>
    /// <param name="vehicles">The vehicle repository.</param>
    /// <param name="rentals">The rental repository.</param>
    /// <param name="clock">The clock service for retrieving the current time.</param>
    /// <param name="uow">The unit of work for managing transactions.</param>
    /// <param name="output">The output port for returning the result of the use case.</param>
    public sealed class ReturnVehicleUseCase(
        IVehicleRepository vehicles,
        IRentalRepository rentals,
        IClock clock,
        IUnitOfWork uow,
        IOutputPortStandard<bool> output) : IUseCase<ReturnVehicleRequest>
    {
        private readonly IVehicleRepository _vehicles = vehicles;
        private readonly IRentalRepository _rentals = rentals;
        private readonly IClock _clock = clock;
        private readonly IUnitOfWork _uow = uow;
        private readonly IOutputPortStandard<bool> _output = output;

        /// <summary>
        /// Executes the use case to return a vehicle.
        /// </summary>
        /// <param name="request">The request containing the vehicle ID to be returned.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Execute(ReturnVehicleRequest request)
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

            var rental = await _rentals.GetActiveByVehicleAsync(request.VehicleId);
            if (rental == null)
            {
                _output.Conflict("No hay alquiler activo para este vehículo.");
                return;
            }

            rental.End(_clock); // aplica validaciones de la entidad
            await _rentals.UpdateAsync(rental);

            vehicle.Return();
            await _vehicles.UpdateAsync(vehicle);

            await _uow.SaveChangesAsync();
            _output.Ok(true);
        }
    }
}
