using Ambev.DeveloperEvaluation.Domain.Entities;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

/// <summary>
/// Provides methods for generating test data for Sale and SaleItem entities using the Bogus library.
/// Ensures consistent data generation for testing scenarios.
/// </summary>
public static class SaleTestData
{
    private static readonly Faker<Sale> SaleFaker = new Faker<Sale>()
        .CustomInstantiator(f => new Sale(
            Guid.NewGuid(),
            f.Name.FullName(),
            Guid.NewGuid(),
            f.Company.CompanyName() + " Branch",
            f.Date.Past()
        ));

    /// <summary>
    /// Generates a valid Sale entity with random properties.
    /// </summary>
    /// <returns>A valid Sale entity.</returns>
    public static Sale GenerateValidSale()
    {
        return SaleFaker.Generate();
    }

    /// <summary>
    /// Generates a valid SaleItem entity with random product name, quantity (1-20), and unit price.
    /// </summary>
    /// <returns>A valid SaleItem entity.</returns>
    public static SaleItem GenerateValidSaleItem()
    {
        var faker = new Faker();
        return new SaleItem(
            Guid.NewGuid(),
            faker.Commerce.ProductName(),
            faker.Random.Number(1, 20),
            faker.Random.Decimal(10.0m, 150.0m)
        );
    }
}
