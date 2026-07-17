using FluentValidation;
using ProductManagementAPI.Application.DTOs;

namespace ProductManagementAPI.Application.Validators
{
    public class ItemRequestValidator : AbstractValidator<ItemRequestDto>
    {
        public ItemRequestValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0)
                .WithMessage("Product Id must be greater than 0.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0.");
        }
    }
}