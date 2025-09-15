using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles;

public sealed class RentVehiclePresenter : BasePresenter, IOutputPortStandard<RentVehicleResponse>
{
    public void Ok(RentVehicleResponse result)
    {
        ActionResult = new OkObjectResult(result);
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
