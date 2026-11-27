using LR_3.Controllers;
using LR_3.Models;
using LR_3.DTOs;

namespace LR_3.Repositories;

public interface ICarContractRepository
{
    Task<IReadOnlyList<CarContract>> GetAllAsync();
    Task<CarContract?> GetByIdAsync(string id);
    Task<CarContract> CreateAsync(CarContract contract);
    Task<bool> ReplaceAsync(string id, CarContract contract);
    Task<bool> DeleteAsync(string id);
    Task<CarContract?> UpdatePartialAsync(string id, UpdateCarContractDto patchDto);

    // Метод отримання активних контрактів
    Task<IReadOnlyList<CarContract>> GetActiveContractsAsync();
    Task<IReadOnlyList<CarContract>> GetByClientIdAsync(string clientId);
}