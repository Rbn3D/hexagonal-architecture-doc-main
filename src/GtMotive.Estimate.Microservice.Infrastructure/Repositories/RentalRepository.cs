using System;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.Repositories;

public sealed class RentalRepository : IRentalRepository
{
    private readonly IMongoCollection<Rental> _rentals;

    public RentalRepository(MongoService mongoService)
    {
        ArgumentNullException.ThrowIfNull(mongoService);
        _rentals = mongoService.Database.GetCollection<Rental>("rentals");
    }

    public async Task AddAsync(Rental rental)
    {
        ArgumentNullException.ThrowIfNull(rental);
        await _rentals.InsertOneAsync(rental);
    }

    public async Task UpdateAsync(Rental rental)
    {
        ArgumentNullException.ThrowIfNull(rental);
        var filter = Builders<Rental>.Filter.Eq(r => r.Id, rental.Id);
        await _rentals.ReplaceOneAsync(filter, rental);
    }

    public async Task<Rental> GetActiveByVehicleAsync(string vehicleId)
    {
        var filter = Builders<Rental>.Filter.And(
            Builders<Rental>.Filter.Eq(r => r.VehicleId, vehicleId),
            Builders<Rental>.Filter.Eq(r => r.EndUtc, null));

        return await _rentals.Find(filter).FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsActiveForPersonAsync(string personId)
    {
        var filter = Builders<Rental>.Filter.And(
            Builders<Rental>.Filter.Eq("PersonId", personId),
            Builders<Rental>.Filter.Eq("EndUtc", (DateTime?)null));

        var count = await _rentals.CountDocumentsAsync(filter);
        return count > 0;
    }
}
