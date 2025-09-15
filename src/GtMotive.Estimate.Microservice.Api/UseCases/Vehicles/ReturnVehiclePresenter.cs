using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases.Vehicles;

public sealed class ReturnVehiclePresenter : BasePresenter, IOutputPortStandard<bool>
{
    public void Ok(bool result)
    {
        ActionResult = new OkObjectResult(new { Success = result, Message = "Vehicle returned successfully" });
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
