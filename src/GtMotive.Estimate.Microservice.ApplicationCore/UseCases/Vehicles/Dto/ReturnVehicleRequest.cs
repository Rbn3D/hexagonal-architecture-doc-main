namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto
{
    /// <summary>
    /// Representa una solicitud para devolver un vehículo.
    /// </summary>
    /// <param name="VehicleId">Identificador único del vehículo.</param>
    public sealed record ReturnVehicleRequest(string VehicleId) : GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces.IUseCaseInput;
}
