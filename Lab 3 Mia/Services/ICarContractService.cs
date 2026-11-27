using LR_3.DTOs;
using LR_3.Models;

namespace Lab_3_Mia.Services;

public interface ICarContractService
{
    Task<CarContractResponseDto> RentCarAsync(RentRequestDto request);
    Task<CarContractResponseDto> CalculateRentalCostAsync(string contractId);
    Task<CarContractResponseDto> ReturnCarAsync(string contractId, ReturnRequestDto request);

    // методи агрегації
    Task<(decimal TotalRevenue, decimal AveragePrice, int ActiveCount)> GetActiveContractsSummaryAsync();
    Task<Car?> GetMostExpensiveAvailableCarAsync();
}