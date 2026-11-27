using FluentValidation;
using LR_3.Models;

namespace LR_3.Validators;

public class CarValidator : AbstractValidator<Car>
{
    public CarValidator()
    {
        RuleFor(x => x.Brand)
            .NotEmpty().WithMessage("Марка є обов'язковою.")
            .MaximumLength(30).WithMessage("Марка не може перевищувати 30 символів.")
            .Matches(@"^[\p{L}\d\- ]+$").WithMessage("Марка містить недопустимі символи.");

        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Модель є обов'язковою.")
            .MaximumLength(30).WithMessage("Модель не може перевищувати 30 символів.");

        RuleFor(x => x.LicensePlate)
            .NotEmpty().WithMessage("Номерний знак є обов'язковим.")
            .Matches(@"^[A-Z]{2}\d{4}[A-Z]{2}$").WithMessage("Номерний знак має формат AA1234BB (великі латинські літери).");

        RuleFor(x => x.Class).IsInEnum().WithMessage("Невідомий клас автомобіля.");

        RuleFor(x => x.DailyRate)
            .GreaterThan(0).WithMessage("Добовий тариф має бути більшим за 0.");

        RuleFor(x => x.Mileage)
            .GreaterThanOrEqualTo(0).WithMessage("Пробіг не може бути від'ємним.");
    }
}