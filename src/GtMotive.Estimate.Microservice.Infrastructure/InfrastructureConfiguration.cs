using System;
using System.Diagnostics.CodeAnalysis;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Interfaces;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Commands;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Dto;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles.Queries;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Infrastructure.Logging;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb;
using GtMotive.Estimate.Microservice.Infrastructure.Repositories;
using GtMotive.Estimate.Microservice.Infrastructure.Telemetry;
using Microsoft.Extensions.DependencyInjection;

[assembly: CLSCompliant(false)]

namespace GtMotive.Estimate.Microservice.Infrastructure
{
    public static class InfrastructureConfiguration
    {
        [ExcludeFromCodeCoverage]
        public static IServiceCollection AddBaseInfrastructure(
            this IServiceCollection services,
            bool isDevelopment)
        {
            // Logging
            services.AddScoped(typeof(IAppLogger<>), typeof(LoggerAdapter<>));

            // Telemetry
            if (!isDevelopment)
            {
                services.AddScoped<ITelemetry, AppTelemetry>();
            }
            else
            {
                services.AddScoped<ITelemetry, NoOpTelemetry>();
            }

            // Clock
            services.AddSingleton<IClock, Time.SystemClock>();

            // MongoDB
            services.AddSingleton<MongoService>();

            // Repositories
            services.AddScoped<IVehicleRepository, VehicleRepository>();
            services.AddScoped<IRentalRepository, RentalRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Use Cases
            services.AddScoped<IUseCase<CreateVehicleRequest>, CreateVehicleUseCase>();
            services.AddScoped<IUseCase<RentVehicleRequest>, RentVehicleUseCase>();
            services.AddScoped<IUseCase<ReturnVehicleRequest>, ReturnVehicleUseCase>();
            services.AddScoped<IUseCase<ListAvailableVehiclesRequest>, ListAvailableVehiclesUseCase>();

            return services;
        }
    }
}
