// Create application user and database
db = db.getSiblingDB('vehiclerental');

// Create collections with sample data
db.createCollection('vehicles');
db.createCollection('rentals');

// Add indexes for better performance
db.vehicles.createIndex({ "Id": 1 }, { unique: true });
db.vehicles.createIndex({ "Status": 1 });
db.vehicles.createIndex({ "ManufacturedAt": 1 });

db.rentals.createIndex({ "Id": 1 }, { unique: true });
db.rentals.createIndex({ "VehicleId": 1 });
db.rentals.createIndex({ "PersonId": 1 });
db.rentals.createIndex({ "EndUtc": 1 });

// Insert sample vehicles
db.vehicles.insertMany([
    {
        "Id": "vehicle-001",
        "Brand": "Toyota",
        "Model": "Corolla",
        "ManufacturedAt": new Date("2022-01-15"),
        "Status": "Available"
    },
    {
        "Id": "vehicle-002", 
        "Brand": "Honda",
        "Model": "Civic",
        "ManufacturedAt": new Date("2021-06-20"),
        "Status": "Available"
    },
    {
        "Id": "vehicle-003",
        "Brand": "Ford",
        "Model": "Focus",
        "ManufacturedAt": new Date("2023-03-10"),
        "Status": "Available"
    }
]);

print("Database initialized with sample data");