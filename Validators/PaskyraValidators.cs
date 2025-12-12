using FluentValidation;
using autominus.DTOs;

namespace autominus.Validators;

public class CreatePaskyraDtoValidator : AbstractValidator<CreatePaskyraDto>
{
    public CreatePaskyraDtoValidator()
    {
        RuleFor(dto => dto.Name).NotEmpty().Length(1, 100);
        RuleFor(dto => dto.Email).NotEmpty().EmailAddress().Length(1, 255);
        RuleFor(dto => dto.TelefonasId).GreaterThan(0);
    }
}
