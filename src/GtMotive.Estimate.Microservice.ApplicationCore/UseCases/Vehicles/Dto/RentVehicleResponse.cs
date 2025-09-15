using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto
{
    /// <summary>
    /// Representa la respuesta al alquilar un vehículo.
    /// </summary>
    /// <param name="RentalId">Identificador único del alquiler.</param>
    /// <param name="VehicleId">Identificador único del vehículo alquilado.</param>
    /// <param name="PersonId">Identificador único de la persona que alquila el vehículo.</param>
    /// <param name="StartUtc">Fecha y hora de inicio del alquiler en formato UTC.</param>
    public sealed record RentVehicleResponse(
        string RentalId,
        string VehicleId,
        string PersonId,
        DateTime StartUtc);
}
