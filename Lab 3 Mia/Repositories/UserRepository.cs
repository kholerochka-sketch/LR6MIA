using MongoDB.Driver;
using LR_3.Documents;
using LR_3.Models;

namespace LR_3.Repositories;

public interface IUserRepository
{
    Task CreateAsync(User user);
    Task<List<User>> GetAsync();
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetAsync(string id);
    Task UpdateAsync(User user);
    Task DeleteAsync(string id);
}

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<UserDocument> _collection;

    public UserRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<UserDocument>("users");
    }

    public async Task<User?> GetAsync(string id)
    {
        var document = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        return document is null ? null : ToModel(document);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var document = await _collection.Find(x => x.Email == email).FirstOrDefaultAsync();
        return document is null ? null : ToModel(document);
    }

    public async Task<List<User>> GetAsync()
    {
        var documents = await _collection.Find(_ => true).ToListAsync();
        return documents.Select(ToModel).ToList();
    }

    public async Task CreateAsync(User user)
    {
        var doc = ToDocument(user);
        await _collection.InsertOneAsync(doc);
        user.Id = doc.Id;
    }

    public async Task UpdateAsync(User user)
        => await _collection.ReplaceOneAsync(x => x.Id == user.Id, ToDocument(user));

    public async Task DeleteAsync(string id)
        => await _collection.DeleteOneAsync(x => x.Id == id);

    private static User ToModel(UserDocument document) => new()
    {
        Id = document.Id,
        Username = document.Username,
        Email = document.Email,
        PasswordHash = document.PasswordHash,
        Role = document.Role,
        RefreshToken = document.RefreshToken,
        RefreshTokenExpiryTime = document.RefreshTokenExpiryTime
    };

    private static UserDocument ToDocument(User user) => new()
    {
        Id = string.IsNullOrEmpty(user.Id) ? MongoDB.Bson.ObjectId.GenerateNewId().ToString() : user.Id,
        Username = user.Username,
        Email = user.Email,
        PasswordHash = user.PasswordHash,
        Role = user.Role,
        RefreshToken = user.RefreshToken,
        RefreshTokenExpiryTime = user.RefreshTokenExpiryTime
    };
}