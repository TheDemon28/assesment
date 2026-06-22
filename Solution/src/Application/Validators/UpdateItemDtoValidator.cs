using Application.DTOs.Item;
using FluentValidation;

namespace Application.Validators;

public class UpdateItemDtoValidator : AbstractValidator<UpdateItemDto>
{
    public UpdateItemDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Valid item Id is required.");

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Valid product Id is required.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than zero.");
    }
}
