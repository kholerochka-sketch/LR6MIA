namespace LR_3.Models;

public class CarContract
{
    public string Id { get; set; } = string.Empty;
    // Зв'язки: один клієнт і один автомобіль можуть мати багато договорів (1 до багатьох)
    public string ClientId { get; set; } = string.Empty;
    public string CarId { get; set; } = string.Empty;

    public int Days { get; set; } = 1;
    public InsuranceType Insurance { get; set; } = InsuranceType.Basic;
    public ContractStatus Status { get; set; } = ContractStatus.Active;
    public DateTime StartDate { get; set; }

    // Фінанси
    public decimal DepositAmount { get; set; }
    public decimal BasePrice { get; set; }
    public int DiscountPercent { get; set; }
    public decimal InsuranceCost { get; set; }
    public decimal TotalPrice { get; set; }

    // Повернення автомобіля
    public int StartMileage { get; set; }
    public int? EndMileage { get; set; }
    public decimal ExtraMileageFee { get; set; }
    public decimal DamageAmount { get; set; }
    public string? DamageDescription { get; set; }
    public decimal DepositRefunded { get; set; }
}

public enum ContractStatus
{
    Active,
    Closed
}

public enum InsuranceType
{
    Basic,
    FullCoverage
}