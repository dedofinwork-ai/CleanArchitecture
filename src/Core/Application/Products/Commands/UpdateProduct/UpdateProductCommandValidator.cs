using FluentValidation;

namespace Application.Products.Commands.UpdateProduct;

/// <summary>
/// Validator for UpdateProductCommand
/// </summary>
public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id is required");
            
        When(x => x.Name != null, () =>
        {
            RuleFor(x => x.Name!)
                .MaximumLength(100).WithMessage("Name must not exceed 100 characters");
        });
        
        When(x => x.Price.HasValue, () =>
        {
            RuleFor(x => x.Price!.Value)
                .GreaterThan(0).WithMessage("Price must be greater than 0");
        });
        
        When(x => x.Stock.HasValue, () =>
        {
            RuleFor(x => x.Stock!.Value)
                .GreaterThanOrEqualTo(0).WithMessage("Stock must be greater than or equal to 0");
        });
    }
}
