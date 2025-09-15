using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto
{
    /// <summary>
    /// Solicitud para crear un vehículo.
    /// </summary>
    /// <param name="Brand">Marca del vehículo.</param>
    /// <param name="Model">Modelo del vehículo.</param>
    /// <param name="ManufacturedAt">Fecha de fabricación del vehículo.</param>
    public sealed record CreateVehicleRequest(
        string Brand,
        string Model,
        DateTime ManufacturedAt) : GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces.IUseCaseInput;
}
