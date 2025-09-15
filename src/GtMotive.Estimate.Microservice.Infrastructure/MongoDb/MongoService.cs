using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Infrastructure.MongoDb.Settings;
using GtMotive.Estimate.Microservice.Infrastructure.Time;
using Microsoft.Extensions.Options;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace GtMotive.Estimate.Microservice.Infrastructure.MongoDb
{
    public class MongoService
    {
        public MongoService(IOptions<MongoDbSettings> options)
        {
            RegisterBsonClasses();
            MongoClient = new MongoClient(options.Value.ConnectionString);
            Database = MongoClient.GetDatabase(options.Value.MongoDbDatabaseName);
        }

        // Constructor for testing
        public MongoService(string connectionString, string databaseName = "vehiclerental")
        {
            RegisterBsonClasses();
            MongoClient = new MongoClient(connectionString);
            Database = MongoClient.GetDatabase(databaseName);
        }

        public MongoClient MongoClient { get; }

        public IMongoDatabase Database { get; }

        private static void RegisterBsonClasses()
        {
            // Register Vehicle entity with custom constructor handling
            if (!BsonClassMap.IsClassMapRegistered(typeof(Vehicle)))
            {
                BsonClassMap.RegisterClassMap<Vehicle>(cm =>
                {
                    // Map specific properties instead of AutoMap to avoid conflicts
                    cm.MapIdProperty(x => x.Id);
                    cm.MapProperty(x => x.Brand);
                    cm.MapProperty(x => x.Model);
                    cm.MapProperty(x => x.ManufacturedAt);
                    cm.MapProperty(x => x.Status);

                    // Map constructor parameters - MongoDB will use this constructor during deserialization
                    cm.MapCreator(v => new Vehicle(
                        v.Id,
                        v.Brand,
                        v.Model,
                        v.ManufacturedAt,
                        new SystemClock()));
                });
            }

            // Register VehicleStatus enum
            if (!BsonClassMap.IsClassMapRegistered(typeof(VehicleStatus)))
            {
                BsonClassMap.RegisterClassMap<VehicleStatus>();
            }

            // Register Rental entity
            if (!BsonClassMap.IsClassMapRegistered(typeof(Rental)))
            {
                BsonClassMap.RegisterClassMap<Rental>(cm =>
                {
                    // Map specific properties with explicit BSON element names
                    cm.MapIdProperty(x => x.Id).SetElementName("_id");
                    cm.MapProperty(x => x.VehicleId).SetElementName("VehicleId");
                    cm.MapProperty(x => x.PersonId).SetElementName("PersonId");
                    cm.MapProperty(x => x.StartUtc).SetElementName("StartUtc");
                    cm.MapProperty(x => x.EndUtc).SetElementName("EndUtc");

                    // Map constructor for deserialization
                    cm.MapCreator(r => new Rental(r.Id, r.VehicleId, r.PersonId, r.StartUtc));
                });
            }
        }
    }
}
