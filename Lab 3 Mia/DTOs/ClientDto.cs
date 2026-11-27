namespace LR_3.DTOs;

// Дані при створенні клієнта (поповнення балансу, вік, стаж)
public class CreateClientDto
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
    public int DrivingExperienceYears { get; set; }
    public decimal Balance { get; set; }
}

// Дані для редагування клієнта
public class UpdateClientDto
{
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public int? Age { get; set; }
    public int? DrivingExperienceYears { get; set; }
    public decimal? Balance { get; set; }
}

// Дані клієнта, які віддаємо клієнту (включаючи Id та BlockedDeposit)
public class ClientResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
    public int DrivingExperienceYears { get; set; }
    public decimal Balance { get; set; }
    public decimal BlockedDeposit { get; set; }
}