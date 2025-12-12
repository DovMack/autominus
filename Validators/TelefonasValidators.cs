using FluentValidation;
using autominus.DTOs;

namespace autominus.Validators;

public class CreateTelefonasDtoValidator : AbstractValidator<CreateTelefonasDto>
{
    public CreateTelefonasDtoValidator()
    {
        RuleFor(dto => dto.PhoneNumber).NotEmpty().NotNull().Matches(@"^\+?[0-9]{8,15}$");
    }
}

public class AddTelefonasToMasinaDtoValidator : AbstractValidator<AddTelefonasToMasinaDto>
{
    public AddTelefonasToMasinaDtoValidator()
    {
        RuleFor(dto => dto)
            .Must(dto => dto.TelefonasId.HasValue || !string.IsNullOrWhiteSpace(dto.PhoneNumber))
            .WithMessage("Either TelefonasId or PhoneNumber must be provided");
        
        RuleFor(dto => dto.PhoneNumber)
            .Matches(@"^\+?[0-9]{8,15}$")
            .When(dto => !string.IsNullOrWhiteSpace(dto.PhoneNumber))
            .WithMessage("Phone number must be 8-15 digits with optional + prefix");
    }
}
