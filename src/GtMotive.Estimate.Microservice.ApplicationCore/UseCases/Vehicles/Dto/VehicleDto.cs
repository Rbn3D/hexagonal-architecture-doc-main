using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto
{
    /// <summary>
    /// Representa los datos de un vehículo.
    /// </summary>
    /// <param name="Id">Identificador único del vehículo.</param>
    /// <param name="Brand">Marca del vehículo.</param>
    /// <param name="Model">Modelo del vehículo.</param>
    /// <param name="ManufacturedAt">Fecha de fabricación del vehículo.</param>
    /// <param name="Status">Estado del vehículo ("Available" | "Rented").</param>
    public sealed record VehicleDto(
        string Id,
        string Brand,
        string Model,
        DateTime ManufacturedAt,
        string Status); // "Available" | "Rented"
}
