namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto
{
    /// <summary>
    /// Representa la respuesta al crear un vehículo.
    /// </summary>
    /// <param name="Id">Identificador único del vehículo.</param>
    /// <param name="Brand">Marca del vehículo.</param>
    /// <param name="Model">Modelo del vehículo.</param>
    public sealed record CreateVehicleResponse(
        string Id,
        string Brand,
        string Model);
}
