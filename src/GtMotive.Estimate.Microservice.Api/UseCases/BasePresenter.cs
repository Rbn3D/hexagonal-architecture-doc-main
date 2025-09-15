using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases
{
    /// <summary>
    /// Base presenter class providing common functionality.
    /// </summary>
    public abstract class BasePresenter
    {
        /// <summary>
        /// Gets or sets the action result from the presenter.
        /// </summary>
        public IActionResult ActionResult { get; protected set; } = new OkResult();
    }
}
