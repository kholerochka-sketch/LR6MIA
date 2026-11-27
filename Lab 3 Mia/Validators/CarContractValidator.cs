using FluentValidation;
using LR_3.Models;

namespace LR_3.Validators;

public class CarContractValidator : AbstractValidator<CarContract>
{
    public CarContractValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty().WithMessage("ID клієнта не може бути порожнім.");
        RuleFor(x => x.CarId).NotEmpty().WithMessage("ID автомобіля не може бути порожнім.");

        RuleFor(x => x.Days)
            .InclusiveBetween(1, 365).WithMessage("Термін оренди — від 1 до 365 діб.");

        RuleFor(x => x.Insurance).IsInEnum().WithMessage("Невідомий тип страхування.");
        RuleFor(x => x.Status).IsInEnum().WithMessage("Невідомий статус договору.");

        RuleFor(x => x.DamageAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Сума збитку не може бути від'ємною.");

        RuleFor(x => x.DamageDescription)
            .Matches(@"^[\p{L}\d\s.,;:()\-]{0,200}$")
            .WithMessage("Опис пошкоджень: до 200 символів, лише літери, цифри та розділові знаки.")
            .When(x => !string.IsNullOrEmpty(x.DamageDescription));
    }
}