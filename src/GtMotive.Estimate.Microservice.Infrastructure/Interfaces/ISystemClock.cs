using Microsoft.Extensions.DependencyInjection;

namespace GtMotive.Estimate.Microservice.Infrastructure.Interfaces
{
    public interface ISystemClock
    {
        IServiceCollection Services { get; }
    }
}
