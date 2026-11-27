namespace LR_3.Models;

public class Car
{
    public string Id { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public CarClass Class { get; set; }
    public decimal DailyRate { get; set; }
    public int Mileage { get; set; }
    public bool IsAvailable { get; set; } = true;
}
public enum CarClass
{
    Economy,
    Business,
    SUV,
    Premium
}