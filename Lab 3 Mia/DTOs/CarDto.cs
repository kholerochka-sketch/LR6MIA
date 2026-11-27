using LR_3.Models;

namespace LR_3.DTOs;

// Дані, які клієнт надсилає при створенні нового авто (без Id!)
public class CreateCarDto
{
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public CarClass Class { get; set; }
    public decimal DailyRate { get; set; }
    public int Mileage { get; set; }
    public bool IsAvailable { get; set; } = true;
}

// Дані для часткового оновлення авто (всі поля optional/nullable)
public class UpdateCarDto
{
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? LicensePlate { get; set; }
    public CarClass? Class { get; set; }
    public decimal? DailyRate { get; set; }
    public int? Mileage { get; set; }
    public bool? IsAvailable { get; set; }
}

// Дані, які API повертає клієнту у відповідь
public class CarResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public CarClass Class { get; set; }
    public decimal DailyRate { get; set; }
    public int Mileage { get; set; }
    public bool IsAvailable { get; set; }
}