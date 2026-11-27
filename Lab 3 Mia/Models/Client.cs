using System.ComponentModel.DataAnnotations;

namespace LR_3.Models;

public class Client
{
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле 'FullName' є обов'язковим.")]
    [MinLength(3, ErrorMessage = "ПІБ має містити щонайменше 3 символи.")]
    [MaxLength(100, ErrorMessage = "ПІБ не може перевищувати 100 символів.")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Поле 'Phone' є обов'язковим.")]
    [RegularExpression(@"^\+?\d{10,15}$", ErrorMessage = "Невалідний номер телефону (приклад: +380671234567).")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Поле 'Email' є обов'язковим.")]
    [EmailAddress(ErrorMessage = "Невалідний формат email.")]
    public string Email { get; set; } = "";

    [Range(18, 100, ErrorMessage = "Вік має бути від 18 до 100 років.")]
    public int Age { get; set; }

    [Range(0, 80, ErrorMessage = "Водійський стаж має бути від 0 до 80 років.")]
    public int DrivingExperienceYears { get; set; }

    [Range(0, 10000000, ErrorMessage = "Баланс не може бути від'ємним.")]
    public decimal Balance { get; set; }

    public decimal BlockedDeposit { get; set; }
}