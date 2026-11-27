using Lab_3_Mia.Data;
using LR_3.Controllers;
using LR_3.Models;
using MongoDB.Driver;
using MongoDB.Bson;
using LR_3.DTOs;

namespace LR_3.Repositories;

public class CarRepository : ICarRepository
{
    private readonly IMongoCollection<CarDocument> _collection;

    public CarRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<CarDocument>("cars");
    }

    public async Task<IReadOnlyList<Car>> GetAllAsync()
    {
        var documents = await _collection.Find(_ => true).ToListAsync();
        return documents.Select(ToModel).ToList();
    }

    public async Task<Car?> GetByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return null;

        var document = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return document == null ? null : ToModel(document);
    }

    public async Task<Car> CreateAsync(Car car)
    {
        var document = ToDocument(car);
        await _collection.InsertOneAsync(document);
        return ToModel(document);
    }

    public async Task<bool> ReplaceAsync(string id, Car car)
    {
        var document = ToDocument(car);
        document.Id = id;
        var result = await _collection.ReplaceOneAsync(x => x.Id == id, document);
        return result.MatchedCount > 0;
    }

    public async Task<Car?> UpdatePartialAsync(string id, UpdateCarDto patchDto)
    {
        var updates = new List<UpdateDefinition<CarDocument>>();
        var update = Builders<CarDocument>.Update;

        if (patchDto.Brand != null) updates.Add(update.Set(x => x.Brand, patchDto.Brand));
        if (patchDto.Model != null) updates.Add(update.Set(x => x.Model, patchDto.Model));
        if (patchDto.LicensePlate != null) updates.Add(update.Set(x => x.LicensePlate, patchDto.LicensePlate));
        if (patchDto.Class.HasValue) updates.Add(update.Set(x => x.Class, patchDto.Class.Value));
        if (patchDto.DailyRate.HasValue) updates.Add(update.Set(x => x.DailyRate, patchDto.DailyRate.Value));
        if (patchDto.Mileage.HasValue) updates.Add(update.Set(x => x.Mileage, patchDto.Mileage.Value));
        if (patchDto.IsAvailable.HasValue) updates.Add(update.Set(x => x.IsAvailable, patchDto.IsAvailable.Value));

        if (updates.Count == 0)
            return await GetByIdAsync(id);

        var options = new FindOneAndUpdateOptions<CarDocument> { ReturnDocument = ReturnDocument.After };
        var document = await _collection.FindOneAndUpdateAsync(x => x.Id == id, update.Combine(updates), options);

        return document is null ? null : ToModel(document);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _collection.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }

    private static Car ToModel(CarDocument doc) => new()
    {
        Id = doc.Id,
        Brand = doc.Brand,
        Model = doc.Model,
        LicensePlate = doc.LicensePlate,
        Class = doc.Class,
        DailyRate = doc.DailyRate,
        Mileage = doc.Mileage,
        IsAvailable = doc.IsAvailable
    };

    private static CarDocument ToDocument(Car car)
    {
        return new CarDocument
        {
            Id = (string.IsNullOrEmpty(car.Id) || car.Id == "string" || !ObjectId.TryParse(car.Id, out _))
     ? ObjectId.GenerateNewId().ToString()
     : car.Id,
            Brand = car.Brand,
            Model = car.Model,
            LicensePlate = car.LicensePlate,
            Class = car.Class,
            DailyRate = car.DailyRate,
            Mileage = car.Mileage,
            IsAvailable = car.IsAvailable
        };
    }
    // Отримати автомобілі за певним класом
    public async Task<IReadOnlyList<Car>> GetByClassAsync(CarClass carClass)
    {
        var documents = await _collection.Find(x => x.Class == carClass).ToListAsync();
        return documents.Select(ToModel).ToList();
    }

    // Отримати тільки доступні автомобілі (IsAvailable == true)
    public async Task<IReadOnlyList<Car>> GetAvailableCarsAsync()
    {
        var documents = await _collection.Find(x => x.IsAvailable).ToListAsync();
        return documents.Select(ToModel).ToList();
    }
}