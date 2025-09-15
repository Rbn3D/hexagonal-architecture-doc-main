using System;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles;

public sealed class CreateVehiclePresenter : BasePresenter, IOutputPortStandard<CreateVehicleResponse>
{
    public void Ok(CreateVehicleResponse result)
    {
        ArgumentNullException.ThrowIfNull(result);
        ActionResult = new CreatedResult($"/api/vehicles/{result.Id}", result);
    }

    public void Invalid(string message)
    {
        ActionResult = new BadRequestObjectResult(message);
    }

    public void NotFound(string message)
    {
        ActionResult = new NotFoundObjectResult(message);
    }

    public void Conflict(string message)
    {
        ActionResult = new ConflictObjectResult(message);
    }
}
