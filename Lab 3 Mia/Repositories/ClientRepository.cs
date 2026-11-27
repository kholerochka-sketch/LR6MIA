using Lab_3_Mia.Data;
using LR_3.Controllers;
using LR_3.Models;
using MongoDB.Bson;
using MongoDB.Driver;
using LR_3.DTOs;

namespace LR_3.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly IMongoCollection<ClientDocument> _collection;

    public ClientRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<ClientDocument>("clients");
    }

    public async Task<IReadOnlyList<Client>> GetAllAsync()
    {
        var documents = await _collection.Find(_ => true).ToListAsync();
        return documents.Select(ToModel).ToList();
    }

    public async Task<Client?> GetByIdAsync(string id)
    {
        // Перевіряємо, чи переданий ID є валідним ObjectId для MongoDB
        if (!ObjectId.TryParse(id, out _))
            return null;

        var document = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return document == null ? null : ToModel(document);
    }

    public async Task<Client> CreateAsync(Client client)
    {
        var document = ToDocument(client);
        await _collection.InsertOneAsync(document);
        return ToModel(document);
    }

    public async Task<bool> ReplaceAsync(string id, Client client)
    {
        var document = ToDocument(client);
        document.Id = id;
        var result = await _collection.ReplaceOneAsync(x => x.Id == id, document);
        return result.MatchedCount > 0;
    }

    public async Task<Client?> UpdatePartialAsync(string id, UpdateClientDto patchDto)
    {
        var updates = new List<UpdateDefinition<ClientDocument>>();
        var update = Builders<ClientDocument>.Update;

        if (patchDto.FullName != null) updates.Add(update.Set(x => x.FullName, patchDto.FullName));
        if (patchDto.Phone != null) updates.Add(update.Set(x => x.Phone, patchDto.Phone));
        if (patchDto.Email != null) updates.Add(update.Set(x => x.Email, patchDto.Email));
        if (patchDto.Age.HasValue) updates.Add(update.Set(x => x.Age, patchDto.Age.Value));
        if (patchDto.DrivingExperienceYears.HasValue) updates.Add(update.Set(x => x.DrivingExperienceYears, patchDto.DrivingExperienceYears.Value));
        if (patchDto.Balance.HasValue) updates.Add(update.Set(x => x.Balance, patchDto.Balance.Value));

        if (updates.Count == 0)
            return await GetByIdAsync(id);

        var options = new FindOneAndUpdateOptions<ClientDocument> { ReturnDocument = ReturnDocument.After };
        var document = await _collection.FindOneAndUpdateAsync(x => x.Id == id, update.Combine(updates), options);

        return document is null ? null : ToModel(document);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var result = await _collection.DeleteOneAsync(x => x.Id == id);
        return result.DeletedCount > 0;
    }

    private static Client ToModel(ClientDocument doc) => new()
    {
        Id = doc.Id,
        FullName = doc.FullName,
        Phone = doc.Phone,
        Email = doc.Email,
        Age = doc.Age,
        DrivingExperienceYears = doc.DrivingExperienceYears,
        Balance = doc.Balance,
        BlockedDeposit = doc.BlockedDeposit
    };

    private static ClientDocument ToDocument(Client client) 
    {
        return new ClientDocument
        {
            // КЛЮЧОВИЙ РЯДОК: якщо id порожній, то створюємо новий 24-значний ObjectId
            Id = string.IsNullOrEmpty(client.Id) ? ObjectId.GenerateNewId().ToString() : client.Id,
            FullName = client.FullName,
            Phone = client.Phone,
            Email = client.Email,
            Age = client.Age,
            DrivingExperienceYears = client.DrivingExperienceYears,
            Balance = client.Balance,
            BlockedDeposit = client.BlockedDeposit
        };
    }
    // Пошук клієнтів за входженням імені (аналог LIKE у SQL)
    public async Task<IReadOnlyList<Client>> SearchByNameAsync(string name)
    {
        var documents = await _collection.Find(x => x.FullName.Contains(name)).ToListAsync();
        return documents.Select(ToModel).ToList();
    }
}

