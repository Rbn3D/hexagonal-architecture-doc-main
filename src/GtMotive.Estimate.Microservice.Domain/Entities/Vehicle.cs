using System;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.Domain.Entities
{
    /// <summary>
    /// Represents a vehicle in the system.
    /// </summary>
    public sealed class Vehicle
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Vehicle"/> class.
        /// </summary>
        /// <param name="id">The unique identifier of the vehicle.</param>
        /// <param name="brand">The brand of the vehicle.</param>
        /// <param name="model">The model of the vehicle.</param>
        /// <param name="manufacturedAt">The manufacturing date of the vehicle.</param>
        /// <param name="clock">The clock used to validate the manufacturing date.</param>
        /// <exception cref="DomainException">Thrown if the vehicle is older than 5 years.</exception>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="clock"/> is null.</exception>
        public Vehicle(string id, string brand, string model, DateTime manufacturedAt, IClock clock)
        {
            ArgumentNullException.ThrowIfNull(clock);

            if (manufacturedAt < clock.UtcNow.Date.AddYears(-5))
            {
                throw new DomainException("Fleet does not allow vehicles > 5 years old.");
            }

            Id = id;
            Brand = brand;
            Model = model;
            ManufacturedAt = manufacturedAt;
        }

        /// <summary>
        /// Gets the vehicle's Id.
        /// </summary>
        public string Id { get; }

        /// <summary>
        /// Gets the brand of the vehicle.
        /// </summary>
        public string Brand { get; }

        /// <summary>
        /// Gets the model of the vehicle.
        /// </summary>
        public string Model { get; }

        /// <summary>
        /// Gets the manufacturing date of the vehicle.
        /// </summary>
        public DateTime ManufacturedAt { get; }

        /// <summary>
        /// Gets the current status of the vehicle.
        /// </summary>
        public VehicleStatus Status { get; private set; } = VehicleStatus.Available;

        /// <summary>
        /// Ensures that the vehicle has not exceeded the 5-year limit since its manufacturing date.
        /// </summary>
        /// <param name="clock">The clock used to validate the manufacturing date.</param>
        /// <exception cref="DomainException">Thrown if the vehicle is older than 5 years.</exception>
        public void EnsureNotExpired(IClock clock)
        {
            ArgumentNullException.ThrowIfNull(clock);

            if (ManufacturedAt < clock.UtcNow.Date.AddYears(-5))
            {
                throw new DomainException("Vehicle exceeds 5 years.");
            }
        }

        /// <summary>
        /// Marks the vehicle as rented.
        /// </summary>
        /// <exception cref="DomainException">Thrown if the vehicle is already rented.</exception>
        public void Rent()
        {
            if (Status == VehicleStatus.Rented)
            {
                throw new DomainException("Vehicle is already rented.");
            }

            Status = VehicleStatus.Rented;
        }

        /// <summary>
        /// Marks the vehicle as available for rental.
        /// </summary>
        public void Return()
        {
            Status = VehicleStatus.Available;
        }
    }
}
