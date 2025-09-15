using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb;

namespace GtMotive.Estimate.Microservice.Infrastructure;

public sealed class UnitOfWork : IUnitOfWork
{
    public UnitOfWork(MongoService mongoService)
    {
        // mongoService parameter is received but not stored as it's not needed for this implementation
        _ = mongoService;
    }

    public async Task<int> Save()
    {
        // MongoDB doesn't have traditional transactions like SQL databases
        // For this implementation, we'll return 1 to indicate success
        // In a more complex scenario, you might use MongoDB transactions
        await Task.CompletedTask;
        return 1;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await Save();
    }
}
