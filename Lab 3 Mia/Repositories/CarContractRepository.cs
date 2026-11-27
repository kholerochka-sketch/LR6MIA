using Lab_3_Mia.Data;
using LR_3.Controllers;
using LR_3.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using LR_3.DTOs;

namespace LR_3.Repositories;

public class CarContractRepository : ICarContractRepository
{
    private readonly IMongoCollection<CarContractDocument> _collection;

    public CarContractRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<CarContractDocument>("contracts");
    }

    public async Task<IReadOnlyList<CarContract>> GetAllAsync()
    {
        var documents = await _collection.Find(_ => true).ToListAsync();
        return documents.Select(ToModel).ToList();
    }

    public async Task<CarContract?> GetByIdAsync(string id)
    {
        // Перевіряємо, чи переданий ID є валідним ObjectId для MongoDB
        if (!ObjectId.TryParse(id, out _))
            return null;

        var document = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return document == null ? null : ToModel(document);
    }

    public async Task<CarContract> CreateAsync(CarContract contract)
    {
        var document = ToDocument(contract);
        await _collection.InsertOneAsync(document);
        return ToModel(document);
    }

    public async Task<bool> ReplaceAsync(string id, CarContract contract)
    {
        var document = ToDocument(contract);
        document.Id = id;
        var result = await _collection.ReplaceOneAsync(x => x.Id == id, document);
        return result.MatchedCount > 0;
    }

    public async Task<CarContract?> UpdatePartialAsync(string id, UpdateCarContractDto patchDto)
    {
        var updates = new List<UpdateDefinition<CarContractDocument>>();
        var update = Builders<CarContractDocument>.Update;

        if (patchDto.Days.HasValue) updates.Add(update.Set(x => x.Days, patchDto.Days.Value));
        if (patchDto.Insurance.HasValue) updates.Add(update.Set(x => x.Insurance, patchDto.Insurance.Value));
        if (patchDto.DamageDescription != null) updates.Add(update.Set(x => x.DamageDescription, patchDto.DamageDescription));

        if (updates.Count == 0)
            return await GetByIdAsync(id);

        var options = new FindOneAndUpdateOptions<CarContractDocument> { ReturnDocument = ReturnDocument.After };
        var document = await _collection.FindOneAndUpdateAsync(x => x.Id == id, update.Combine(updates), options);

        return document is null ? null : ToModel(document);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _collection.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }

    private static CarContract ToModel(CarContractDocument doc) => new()
    {
        Id = doc.Id,
        ClientId = doc.ClientId,
        CarId = doc.CarId,
        Days = doc.Days,
        Insurance = doc.Insurance,
        Status = doc.Status,
        StartDate = doc.StartDate,
        DepositAmount = doc.DepositAmount,
        BasePrice = doc.BasePrice,
        DiscountPercent = doc.DiscountPercent,
        InsuranceCost = doc.InsuranceCost,
        TotalPrice = doc.TotalPrice,
        StartMileage = doc.StartMileage,
        EndMileage = doc.EndMileage,
        ExtraMileageFee = doc.ExtraMileageFee,
        DamageAmount = doc.DamageAmount,
        DamageDescription = doc.DamageDescription,
        DepositRefunded = doc.DepositRefunded
    };

    private static CarContractDocument ToDocument(CarContract contract)
    {
        return new CarContractDocument
        {
            Id = string.IsNullOrEmpty(contract.Id) ? ObjectId.GenerateNewId().ToString() : contract.Id,
            ClientId = contract.ClientId,
            CarId = contract.CarId,
            Days = contract.Days,
            Insurance = contract.Insurance,
            Status = contract.Status,
            StartDate = contract.StartDate,
            DepositAmount = contract.DepositAmount,
            BasePrice = contract.BasePrice,
            DiscountPercent = contract.DiscountPercent,
            InsuranceCost = contract.InsuranceCost,
            TotalPrice = contract.TotalPrice,
            StartMileage = contract.StartMileage,
            EndMileage = contract.EndMileage,
            ExtraMileageFee = contract.ExtraMileageFee,
            DamageAmount = contract.DamageAmount,
            DamageDescription = contract.DamageDescription,
            DepositRefunded = contract.DepositRefunded
        };
    }
    // Отримати тільки активні договори
    public async Task<IReadOnlyList<CarContract>> GetActiveContractsAsync()
    {
        var documents = await _collection.Find(x => x.Status == ContractStatus.Active).ToListAsync();
        return documents.Select(ToModel).ToList();
    }

    // Отримати договори конкретного клієнта
    public async Task<IReadOnlyList<CarContract>> GetByClientIdAsync(string clientId)
    {
        var documents = await _collection.Find(x => x.ClientId == clientId).ToListAsync();
        return documents.Select(ToModel).ToList();
    }
}