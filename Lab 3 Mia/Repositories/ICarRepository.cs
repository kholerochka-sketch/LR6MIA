using LR_3.Controllers; 
using LR_3.Models;
using LR_3.DTOs;

namespace LR_3.Repositories;

public interface ICarRepository
{
    Task<IReadOnlyList<Car>> GetAllAsync();
    Task<Car?> GetByIdAsync(string id);
    Task<Car> CreateAsync(Car car);
    Task<bool> ReplaceAsync(string id, Car car);
    Task<bool> DeleteAsync(string id);
    Task<Car?> UpdatePartialAsync(string id, UpdateCarDto patchDto);

    Task<IReadOnlyList<Car>> GetByClassAsync(CarClass carClass);
    Task<IReadOnlyList<Car>> GetAvailableCarsAsync();
}