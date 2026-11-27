using LR_3.Models;

namespace LR_3.DTOs;

public class CreateCarContractDto
{
    public string ClientId { get; set; } = string.Empty;
    public string CarId { get; set; } = string.Empty;
    public int Days { get; set; } = 1;
    public InsuranceType Insurance { get; set; } = InsuranceType.Basic;
}

// Запит на оформлення оренди (Бізнес-задача 1)
public class RentRequestDto
{
    public string ClientId { get; set; } = string.Empty;
    public string CarId { get; set; } = string.Empty;
    public int Days { get; set; } = 1;
    public InsuranceType Insurance { get; set; } = InsuranceType.Basic;
}

// Запит на повернення автомобіля (Бізнес-задача 3)
public class ReturnRequestDto
{
    public int EndMileage { get; set; }
    public decimal DamageAmount { get; set; }
    public string? DamageDescription { get; set; }
}

// Редагування окремих полів договору
public class UpdateCarContractDto
{
    public int? Days { get; set; }
    public InsuranceType? Insurance { get; set; }
    public string? DamageDescription { get; set; }
}

// Повний результат договору, який повертає API
public class CarContractResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string CarId { get; set; } = string.Empty;
    public int Days { get; set; }
    public InsuranceType Insurance { get; set; }
    public ContractStatus Status { get; set; }
    public DateTime StartDate { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal BasePrice { get; set; }
    public int DiscountPercent { get; set; }
    public decimal InsuranceCost { get; set; }
    public decimal TotalPrice { get; set; }
    public int StartMileage { get; set; }
    public int? EndMileage { get; set; }
    public decimal ExtraMileageFee { get; set; }
    public decimal DamageAmount { get; set; }
    public string? DamageDescription { get; set; }
    public decimal DepositRefunded { get; set; }
}