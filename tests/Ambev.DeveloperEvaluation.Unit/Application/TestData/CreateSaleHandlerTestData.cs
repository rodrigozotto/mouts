using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain;

/// <summary>
/// Provides methods for generating test data for CreateSaleHandler using the Bogus library.
/// Centralizes test data generation to ensure consistency across test cases.
/// </summary>
public static class CreateSaleHandlerTestData
{
    private static readonly Faker<CreateSaleCommand> CreateSaleHandlerFaker = new Faker<CreateSaleCommand>()
        .RuleFor(c => c.CustomerId, f => Guid.NewGuid())
        .RuleFor(c => c.CustomerName, f => f.Name.FullName())
        .RuleFor(c => c.BranchId, f => Guid.NewGuid())
        .RuleFor(c => c.BranchName, f => f.Company.CompanyName() + " Branch")
        .RuleFor(c => c.Items, f => new List<CreateSaleItemCommandItem>
        {
            new()
            {
                ProductId = Guid.NewGuid(),
                ProductName = f.Commerce.ProductName(),
                Quantity = f.Random.Number(1, 20),
                UnitPrice = f.Random.Decimal(10.0m, 150.0m)
            }
        });

    /// <summary>
    /// Generates a valid CreateSaleCommand with randomized data.
    /// </summary>
    /// <returns>A valid CreateSaleCommand.</returns>
    public static CreateSaleCommand GenerateValidCommand()
    {
        return CreateSaleHandlerFaker.Generate();
    }
}
