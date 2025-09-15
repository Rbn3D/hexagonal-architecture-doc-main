using GtMotive.Estimate.Microservice.Api.UseCases.Vehicles;
using Microsoft.Extensions.DependencyInjection;

namespace GtMotive.Estimate.Microservice.Api.DependencyInjection
{
    public static class UserInterfaceExtensions
    {
        public static IServiceCollection AddPresenters(this IServiceCollection services)
        {
            // Vehicle presenters
            services.AddScoped<CreateVehiclePresenter>();
            services.AddScoped<RentVehiclePresenter>();
            services.AddScoped<ReturnVehiclePresenter>();
            services.AddScoped<ListAvailableVehiclesPresenter>();

            return services;
        }
    }
}
