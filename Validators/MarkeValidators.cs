using FluentValidation;
using autominus.DTOs;

namespace autominus.Validators;

public class CreateMarkeDtoValidator : AbstractValidator<CreateMarkeDto>
{
    public CreateMarkeDtoValidator()
    {
        RuleFor(dto => dto.Name).NotEmpty().NotNull().Length(min: 1, max: 50);
        RuleFor(dto => dto.Description).NotEmpty().NotNull().Length(min: 1, max: 255);
    }
}

public class UpdateMarkeDtoValidator : AbstractValidator<UpdateMarkeDto>
{
    public UpdateMarkeDtoValidator()
    {
        RuleFor(dto => dto.Description).NotEmpty().NotNull().Length(min: 1, max: 255);
    }
}
