using System;

namespace GtMotive.Estimate.Microservice.Domain.Interfaces
{
    /// <summary>
    /// Provides the current time in UTC. Always use this for business logic.
    /// </summary>
    public interface IClock
    {
        /// <summary>
        /// Gets the current time in UTC.
        /// </summary>
        DateTime UtcNow { get; }
    }
}
