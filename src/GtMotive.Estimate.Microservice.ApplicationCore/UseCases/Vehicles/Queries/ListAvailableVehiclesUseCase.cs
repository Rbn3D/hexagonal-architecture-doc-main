using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Queries
{
    /// <summary>
    /// Use case for listing available vehicles.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="ListAvailableVehiclesUseCase"/> class.
    /// </remarks>
    /// <param name="vehicles">The vehicle repository.</param>
    /// <param name="clock">The clock service.</param>
    /// <param name="output">The output port for the result.</param>
    public sealed class ListAvailableVehiclesUseCase(
        IVehicleRepository vehicles,
        IClock clock,
        IOutputPortStandard<IReadOnlyList<VehicleDto>> output) : IUseCase<ListAvailableVehiclesRequest>
    {
        private readonly IVehicleRepository _vehicles = vehicles;
        private readonly IClock _clock = clock;
        private readonly IOutputPortStandard<IReadOnlyList<VehicleDto>> _output = output;

        /// <summary>
        /// Executes the use case to list available vehicles.
        /// </summary>
        /// <param name="requestInput">The request input (not used).</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Execute(ListAvailableVehiclesRequest requestInput)
        {
            // Filtra por disponibles y, si tu repo lo contempla, por los <= 5 años
            var items = await _vehicles.ListAvailableAsync(_clock.UtcNow.Date);

            var dtos = items.Select(v => new VehicleDto(
                v.Id,
                v.Brand,
                v.Model,
                v.ManufacturedAt,
                v.Status.ToString())).ToList();

            _output.Ok(dtos);
        }
    }
}
