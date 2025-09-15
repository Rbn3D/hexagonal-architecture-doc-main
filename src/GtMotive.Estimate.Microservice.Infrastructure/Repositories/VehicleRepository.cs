using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.Repositories;

public sealed class VehicleRepository : IVehicleRepository
{
    private readonly IMongoCollection<Vehicle> _vehicles;

    public VehicleRepository(MongoService mongoService)
    {
        ArgumentNullException.ThrowIfNull(mongoService);
        _vehicles = mongoService.Database.GetCollection<Vehicle>("vehicles");
    }

    public async Task<Vehicle> GetByIdAsync(string id)
    {
        var filter = Builders<Vehicle>.Filter.Eq(v => v.Id, id);
        return await _vehicles.Find(filter).FirstOrDefaultAsync();
    }

    public async Task AddAsync(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        await _vehicles.InsertOneAsync(vehicle);
    }

    public async Task UpdateAsync(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        var filter = Builders<Vehicle>.Filter.Eq(v => v.Id, vehicle.Id);
        await _vehicles.ReplaceOneAsync(filter, vehicle);
    }

    public async Task<IReadOnlyList<Vehicle>> ListAvailableAsync(DateTime todayUtc)
    {
        // Filter by available status and not older than 5 years
        var cutoffDate = todayUtc.Date.AddYears(-5);

        var filter = Builders<Vehicle>.Filter.And(
            Builders<Vehicle>.Filter.Eq("Status", VehicleStatus.Available),
            Builders<Vehicle>.Filter.Gte("ManufacturedAt", cutoffDate));

        var vehicles = await _vehicles.Find(filter).ToListAsync();
        return vehicles.AsReadOnly();
    }
}
