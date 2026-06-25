using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.UpdateSale;

public class UpdateSaleRequestValidator : AbstractValidator<UpdateSaleRequest>
{
    public UpdateSaleRequestValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("CustomerId is required.");
        RuleFor(x => x.CustomerName).NotEmpty().WithMessage("CustomerName is required.");
        RuleFor(x => x.BranchId).NotEmpty().WithMessage("BranchId is required.");
        RuleFor(x => x.BranchName).NotEmpty().WithMessage("BranchName is required.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("Sale must contain at least one item.");

        RuleForEach(x => x.Items).SetValidator(new UpdateSaleItemRequestItemValidator());
    }
}

public class UpdateSaleItemRequestItemValidator : AbstractValidator<UpdateSaleItemRequestItem>
{
    public UpdateSaleItemRequestItemValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty().WithMessage("ProductId is required.");
        RuleFor(x => x.ProductName).NotEmpty().WithMessage("ProductName is required.");
        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Quantity must be greater than zero.")
            .LessThanOrEqualTo(20).WithMessage("It's not possible to sell above 20 identical items.");
        RuleFor(x => x.UnitPrice).GreaterThanOrEqualTo(0).WithMessage("UnitPrice cannot be negative.");
    }
}
