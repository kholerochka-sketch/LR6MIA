using LR_3.Controllers; 
using LR_3.Models;
using LR_3.DTOs;

namespace LR_3.Repositories;


public interface IClientRepository
{
    Task<IReadOnlyList<Client>> GetAllAsync();
    Task<Client?> GetByIdAsync(string id);
    Task<Client> CreateAsync(Client client);
    Task<bool> ReplaceAsync(string id, Client client);
    Task<bool> DeleteAsync(string id);
    Task<Client?> UpdatePartialAsync(string id, UpdateClientDto patchDto);

    // Метод пошуку клієнта за іменем (Contains)
    Task<IReadOnlyList<Client>> SearchByNameAsync(string name);
}