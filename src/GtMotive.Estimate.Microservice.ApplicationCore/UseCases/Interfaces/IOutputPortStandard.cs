namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces
{
    /// <summary>
    /// Standard output port for use cases with success and error handling.
    /// </summary>
    /// <typeparam name="T">The type of the success result.</typeparam>
    public interface IOutputPortStandard<in T>
    {
        /// <summary>
        /// Success case with <paramref name="result"/>.
        /// </summary>
        /// <param name="result">The result data.</param>
        void Ok(T result);

        /// <summary>
        /// Invalid input case.
        /// </summary>
        /// <param name="message">Error message.</param>
        void Invalid(string message);

        /// <summary>
        /// Not found case.
        /// </summary>
        /// <param name="message">Error message.</param>
        void NotFound(string message);

        /// <summary>
        /// Conflict case (business rule violation).
        /// </summary>
        /// <param name="message">Error message.</param>
        void Conflict(string message);
    }
}
