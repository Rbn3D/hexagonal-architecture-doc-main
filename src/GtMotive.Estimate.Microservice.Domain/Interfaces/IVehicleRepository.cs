using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Repository interface for Vehicle entities.
    /// </summary>
    public interface IVehicleRepository
    {
        /// <summary>
        /// Gets a vehicle by its identifier.
        /// </summary>
        /// <param name="id">Vehicle identifier.</param>
        /// <returns>Vehicle if found, null otherwise.</returns>
        Task<Vehicle> GetByIdAsync(string id);

        /// <summary>
        /// Adds a new vehicle to the repository.
        /// </summary>
        /// <param name="vehicle">Vehicle to add.</param>
        /// <returns>Task representing the operation.</returns>
        Task AddAsync(Vehicle vehicle);

        /// <summary>
        /// Updates an existing vehicle in the repository.
        /// </summary>
        /// <param name="vehicle">Vehicle to update.</param>
        /// <returns>Task representing the operation.</returns>
        Task UpdateAsync(Vehicle vehicle);

        /// <summary>
        /// Devuelve los vehículos disponibles a fecha <paramref name="todayUtc"/>.
        /// La implementación puede (y debería) excluir los que superen 5 años.
        /// </summary>
        /// <param name="todayUtc">Current date for age validation.</param>
        /// <returns>List of available vehicles.</returns>
        Task<IReadOnlyList<Vehicle>> ListAvailableAsync(DateTime todayUtc);
    }
}
