using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces;

/// <summary>
/// Repository interface for Rental entities.
/// </summary>
public interface IRentalRepository
{
    /// <summary>
    /// Adds a new rental to the repository.
    /// </summary>
    /// <param name="rental">Rental to add.</param>
    /// <returns>Task representing the operation.</returns>
    Task AddAsync(Rental rental);

    /// <summary>
    /// Updates an existing rental in the repository.
    /// </summary>
    /// <param name="rental">Rental to update.</param>
    /// <returns>Task representing the operation.</returns>
    Task UpdateAsync(Rental rental);

    /// <summary>
    /// Obtiene el alquiler activo (EndUtc == null) para un vehículo, si existe.
    /// </summary>
    /// <param name="vehicleId">Vehicle identifier.</param>
    /// <returns>Active rental if found, null otherwise.</returns>
    Task<Rental> GetActiveByVehicleAsync(string vehicleId);

    /// <summary>
    /// Indica si la persona ya tiene un alquiler activo.
    /// </summary>
    /// <param name="personId">Person identifier.</param>
    /// <returns>True if person has active rental, false otherwise.</returns>
    Task<bool> ExistsActiveForPersonAsync(string personId);
}
