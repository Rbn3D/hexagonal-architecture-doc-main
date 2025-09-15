namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto
{
    /// <summary>
    /// Solicitud para alquilar un vehículo.
    /// </summary>
    /// <param name="VehicleId">Identificador único del vehículo a alquilar.</param>
    /// <param name="PersonId">Identificador único de la persona que alquila el vehículo.</param>
    public sealed record RentVehicleRequest(
        string VehicleId,
        string PersonId) : GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces.IUseCaseInput;
}
