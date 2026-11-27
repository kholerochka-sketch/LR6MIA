using LR_3.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalIntegrationTests;

public class DatabaseSeeder
{
    private readonly IMongoDatabase _db;

    public DatabaseSeeder(IMongoDatabase db)
    {
        _db = db;
    }

    public async Task SeedAsync()
    {
        var carCollection = _db.GetCollection<CarDocument>("cars");
        var contractCollection = _db.GetCollection<CarContractDocument>("contracts");

        // Очищаємо бази перед кожним тестом для повної ізоляції
        await carCollection.DeleteManyAsync(FilterDefinition<CarDocument>.Empty);
        await contractCollection.DeleteManyAsync(FilterDefinition<CarContractDocument>.Empty);

        // Початкові тестові автомобілі
        var seededCars = new List<CarDocument>
        {
            new CarDocument
            {
                Id = "6748a68293acd000228f0001",
                Brand = "Toyota",
                Model = "Camry",
                LicensePlate = "BX1111AA",
                Class = CarClass.Business,
                DailyRate = 1200m,
                Mileage = 45000,
                IsAvailable = true
            },
            new CarDocument
            {
                Id = "6748a68293acd000228f0002",
                Brand = "BMW",
                Model = "X5",
                LicensePlate = "BX2222BB",
                Class = CarClass.SUV,
                DailyRate = 2500m,
                Mileage = 20000,
                IsAvailable = true
            }
        };

        await carCollection.InsertManyAsync(seededCars);
    }
}