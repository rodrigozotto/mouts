using Ambev.DeveloperEvaluation.Application.Sales.ListSales;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="ListSalesHandler"/> application query handler.
/// </summary>
public class ListSalesHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ListSalesHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListSalesHandlerTests"/> class.
    /// Sets up mocks and dependencies for the handler.
    /// </summary>
    public ListSalesHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new ListSalesHandler(_saleRepository, _mapper);
    }

    /// <summary>
    /// Tests that a request with valid query parameters (page, size, order) returns a paginated list of sales.
    /// </summary>
    [Fact(DisplayName = "Given valid query When listing sales Then returns success response")]
    public async Task Handle_ValidRequest_ReturnsSuccessResponse()
    {
        var query = new ListSalesQuery { Page = 1, Size = 10, Order = "saleNumber" };
        var sales = new List<Sale>
        {
            SaleTestData.GenerateValidSale()
        };

        var mappedItems = new List<ListSalesResultItem>
        {
            new() { Id = sales[0].Id, SaleNumber = sales[0].SaleNumber }
        };

        _saleRepository.ListAsync(
            query.Page,
            query.Size,
            query.Order,
            query.CustomerId,
            query.BranchId,
            query.IsCancelled,
            Arg.Any<CancellationToken>())
            .Returns((sales, 1));

        _mapper.Map<List<ListSalesResultItem>>(sales).Returns(mappedItems);

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
        result.TotalCount.Should().Be(1);
        result.CurrentPage.Should().Be(1);
        result.PageSize.Should().Be(10);
        await _saleRepository.Received(1).ListAsync(
            query.Page,
            query.Size,
            query.Order,
            query.CustomerId,
            query.BranchId,
            query.IsCancelled,
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that a request with invalid query parameters (e.g. page = 0) throws a validation exception.
    /// </summary>
    [Fact(DisplayName = "Given invalid query When listing sales Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        var query = new ListSalesQuery { Page = 0, Size = 10 };

        var act = () => _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }
}
