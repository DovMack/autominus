using FluentValidation;
using autominus.DTOs;

namespace autominus.Validators;

public class CreateMasinosDtoValidator : AbstractValidator<CreateMasinosDto>
{
    public CreateMasinosDtoValidator()
    {
        RuleFor(dto => dto.Name).NotEmpty().Length(1, 50);
        RuleFor(dto => dto.Description).NotEmpty().Length(1, 255);
        RuleFor(dto => dto.Price).NotNull().GreaterThan(0).Must(HaveTwoDecimalPlaces).WithMessage("Price must have exactly two decimal places.");
    }

    private bool HaveTwoDecimalPlaces(decimal price)
    {
        return decimal.Truncate(price * 100) == price * 100;
    }
}

public class UpdateMasinosDtoValidator : AbstractValidator<UpdateMasinosDto>
{
    public UpdateMasinosDtoValidator()
    {
        When(dto => dto.Description is not null, () =>
        {
            RuleFor(x => x.Description).NotEmpty().Length(1, 255);
        });

        When(dto => dto.Price.HasValue, () =>
        {
            RuleFor(x => x.Price.Value)
                .GreaterThan(0).WithMessage("When provided, price must be greater than zero.")
                .Must(HaveTwoDecimalPlaces).WithMessage("When provided, price must have exactly two decimal places.");
        });
    }

    private bool HaveTwoDecimalPlaces(decimal price)
    {
        return decimal.Truncate(price * 100) == price * 100;
    }
}
