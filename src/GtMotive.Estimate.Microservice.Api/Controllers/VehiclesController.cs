using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Queries;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controllers;

/// <summary>
/// Vehicle management controller.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class VehiclesController : ControllerBase
{
    private readonly IAppLogger<VehiclesController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="VehiclesController"/> class.
    /// </summary>
    /// <param name="logger">Logger instance.</param>
    public VehiclesController(IAppLogger<VehiclesController> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    /// <summary>
    /// Create a new vehicle in the fleet.
    /// </summary>
    /// <param name="request">Vehicle creation request.</param>
    /// <param name="useCase">Create vehicle use case.</param>
    /// <param name="presenter">Response presenter.</param>
    /// <returns>Created vehicle information.</returns>
    /// <response code="201">Vehicle created successfully.</response>
    /// <response code="400">Invalid request data.</response>
    [HttpPost]
    [ProducesResponseType(typeof(CreateVehicleResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateVehicle(
        [FromBody][Required] CreateVehicleRequest request,
        [FromServices] IUseCase<CreateVehicleRequest> useCase,
        [FromServices] CreateVehiclePresenter presenter)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(useCase);
        ArgumentNullException.ThrowIfNull(presenter);

        _logger.LogDebug("Creating vehicle: {@Request}", request);

        await useCase.Execute(request);
        return presenter.ActionResult;
    }

    /// <summary>
    /// List all available vehicles in the fleet.
    /// </summary>
    /// <param name="useCase">List vehicles use case.</param>
    /// <param name="presenter">Response presenter.</param>
    /// <returns>List of available vehicles.</returns>
    /// <response code="200">Successfully retrieved available vehicles.</response>
    [HttpGet]
    [ProducesResponseType(typeof(VehicleDto[]), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListAvailableVehicles(
        [FromServices] IUseCase<ListAvailableVehiclesRequest> useCase,
        [FromServices] ListAvailableVehiclesPresenter presenter)
    {
        ArgumentNullException.ThrowIfNull(useCase);
        ArgumentNullException.ThrowIfNull(presenter);

        _logger.LogDebug("Listing available vehicles");

        await useCase.Execute(new ListAvailableVehiclesRequest());
        return presenter.ActionResult;
    }

    /// <summary>
    /// Rent a vehicle.
    /// </summary>
    /// <param name="request">Rental request.</param>
    /// <param name="useCase">Rent vehicle use case.</param>
    /// <param name="presenter">Response presenter.</param>
    /// <returns>Rental information.</returns>
    /// <response code="200">Vehicle rented successfully.</response>
    /// <response code="400">Invalid request data.</response>
    /// <response code="404">Vehicle not found.</response>
    /// <response code="409">Conflict - vehicle already rented or person has active rental.</response>
    [HttpPost("rent")]
    [ProducesResponseType(typeof(RentVehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RentVehicle(
        [FromBody][Required] RentVehicleRequest request,
        [FromServices] IUseCase<RentVehicleRequest> useCase,
        [FromServices] RentVehiclePresenter presenter)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(useCase);
        ArgumentNullException.ThrowIfNull(presenter);

        _logger.LogDebug("Renting vehicle: {@Request}", request);

        await useCase.Execute(request);
        return presenter.ActionResult;
    }

    /// <summary>
    /// Return a rented vehicle.
    /// </summary>
    /// <param name="request">Return request.</param>
    /// <param name="useCase">Return vehicle use case.</param>
    /// <param name="presenter">Response presenter.</param>
    /// <returns>Return confirmation.</returns>
    /// <response code="200">Vehicle returned successfully.</response>
    /// <response code="400">Invalid request data.</response>
    /// <response code="404">Vehicle not found.</response>
    /// <response code="409">Conflict - no active rental for this vehicle.</response>
    [HttpPost("return")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ReturnVehicle(
        [FromBody][Required] ReturnVehicleRequest request,
        [FromServices] IUseCase<ReturnVehicleRequest> useCase,
        [FromServices] ReturnVehiclePresenter presenter)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(useCase);
        ArgumentNullException.ThrowIfNull(presenter);

        _logger.LogDebug("Returning vehicle: {@Request}", request);

        await useCase.Execute(request);
        return presenter.ActionResult;
    }
}
