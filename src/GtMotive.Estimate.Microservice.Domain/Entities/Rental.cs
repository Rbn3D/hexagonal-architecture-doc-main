using System;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.Domain.Entities
{
    /// <summary>
    /// Represents a vehicle rental.
    /// </summary>
    public sealed class Rental
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Rental"/> class.
        /// Creates a rental that has already started.
        /// </summary>
        /// <param name="id">Rental identifier.</param>
        /// <param name="vehicleId">Vehicle identifier.</param>
        /// <param name="personId">Person identifier.</param>
        /// <param name="startUtcUtc">Start date/time in UTC.</param>
        /// <exception cref="DomainException">Thrown when any parameter is invalid.</exception>
        public Rental(string id, string vehicleId, string personId, DateTime startUtcUtc)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new DomainException("Id is required.");
            }

            if (string.IsNullOrWhiteSpace(vehicleId))
            {
                throw new DomainException("VehicleId is required.");
            }

            if (string.IsNullOrWhiteSpace(personId))
            {
                throw new DomainException("PersonId is required.");
            }

            if (startUtcUtc.Kind != DateTimeKind.Utc)
            {
                throw new DomainException("StartUtc must be in UTC.");
            }

            Id = id;
            VehicleId = vehicleId;
            PersonId = personId;
            StartUtc = startUtcUtc;
        }

        /// <summary>Gets the unique identifier for the rental.</summary>
        public string Id { get; }

        /// <summary>Gets the unique identifier for the rented vehicle.</summary>
        public string VehicleId { get; }

        /// <summary>Gets the unique identifier for the person renting the vehicle.</summary>
        public string PersonId { get; }

        /// <summary>Gets the start date/time in UTC.</summary>
        public DateTime StartUtc { get; }

        /// <summary>Gets the s end date/time in UTC (null = rental is active).</summary>
        public DateTime? EndUtc { get; private set; }

        /// <summary>Gets a value indicating whether whether the rental is currently active.</summary>
        public bool IsActive => EndUtc is null;

        /// <summary>
        /// Convenient factory to start a rental at the current moment (UTC).
        /// </summary>
        /// <param name="vehicleId">Vehicle identifier.</param>
        /// <param name="personId">Person identifier.</param>
        /// <param name="clock">Clock providing the current UTC time.</param>
        /// <returns>A new active rental.</returns>
        public static Rental CreateOpen(string vehicleId, string personId, IClock clock)
        {
            ArgumentNullException.ThrowIfNull(clock);
            return new(Guid.NewGuid().ToString(), vehicleId, personId, clock.UtcNow);
        }

        /// <summary>
        /// Marks the return of the vehicle. Can only be executed once and cannot be earlier than the start.
        /// </summary>
        /// <param name="endUtc">End date/time in UTC.</param>
        /// <exception cref="DomainException">Thrown if the rental is already closed or the end time is invalid.</exception>
        public void End(DateTime endUtc)
        {
            if (endUtc.Kind != DateTimeKind.Utc)
            {
                throw new DomainException("EndUtc must be in UTC.");
            }

            if (!IsActive)
            {
                throw new DomainException("The rental is already closed.");
            }

            if (endUtc < StartUtc)
            {
                throw new DomainException("Return cannot be earlier than the start.");
            }

            EndUtc = endUtc;
        }

        /// <summary>
        /// Shortcut to end the rental using the system or test clock.
        /// </summary>
        /// <param name="clock">Clock providing the current UTC time.</param>
        public void End(IClock clock)
        {
            ArgumentNullException.ThrowIfNull(clock);

            End(clock.UtcNow);
        }
    }
}
