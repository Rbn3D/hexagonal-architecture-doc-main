using GtMotive.Estimate.Microservice.Api.UseCases.Dto;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases
{
    public sealed class WebApiPresenter<T> :
               IOutputPortStandard<T>,
               IWebApiPresenter
               where T : IUseCaseOutput
    {
        public IActionResult Result { get; private set; }

        // Implementación de IWebApiPresenter
        public IActionResult ActionResult => Result!;

        // Implementación de IOutputPortStandard<T>
        public void Ok(T result) =>
            Result = new OkObjectResult(result);

        public void NotFound(string message) =>
            Result = new NotFoundObjectResult(new { error = new ApiError("not_found", message) });

        public void StandardHandle(T response) =>
            Result = new OkObjectResult(response);

        // Métodos adicionales para otros códigos de estado
        public void Created(string resourceLocation, object body = null) =>
            Result = new CreatedResult(resourceLocation, body ?? new { });

        public void Invalid(string message) =>
            Result = new BadRequestObjectResult(new { error = new ApiError("invalid_request", message) });

        public void Conflict(string message) =>
            Result = new ConflictObjectResult(new { error = new ApiError("conflict", message) });

        public void Unauthorized(string message = null) =>
            Result = new UnauthorizedObjectResult(new { error = new ApiError("unauthorized", message ?? "Unauthorized") });

        public void Forbidden(string message = null) =>
            Result = new ObjectResult(new { error = new ApiError("forbidden", message ?? "Forbidden") })
            { StatusCode = StatusCodes.Status403Forbidden };
    }
}
