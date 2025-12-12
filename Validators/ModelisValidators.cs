using FluentValidation;
using autominus.DTOs;

namespace autominus.Validators;

public class CreateModelisDtoValidator : AbstractValidator<CreateModelisDto>
{
    public CreateModelisDtoValidator()
    {
        RuleFor(dto => dto.Name).NotEmpty().NotNull().Length(min: 1, max: 50);
        RuleFor(dto => dto.Description).NotEmpty().NotNull().Length(min: 1, max: 255);
    }
}

public class UpdateModelisDtoValidator : AbstractValidator<UpdateModelisDto>
{
    public UpdateModelisDtoValidator()
    {
        RuleFor(dto => dto.Description).NotEmpty().NotNull().Length(min: 1, max: 255);
    }
}
