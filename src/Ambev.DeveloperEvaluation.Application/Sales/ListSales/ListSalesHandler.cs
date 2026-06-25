using AutoMapper;
using MediatR;
using FluentValidation;
using Ambev.DeveloperEvaluation.Domain.Repositories;

namespace Ambev.DeveloperEvaluation.Application.Sales.ListSales;

public class ListSalesHandler : IRequestHandler<ListSalesQuery, ListSalesResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;

    public ListSalesHandler(ISaleRepository saleRepository, IMapper mapper)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
    }

    public async Task<ListSalesResult> Handle(ListSalesQuery query, CancellationToken cancellationToken)
    {
        var validator = new ListSalesValidator();
        var validationResult = await validator.ValidateAsync(query, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var (sales, totalCount) = await _saleRepository.ListAsync(
            query.Page,
            query.Size,
            query.Order,
            query.CustomerId,
            query.BranchId,
            query.IsCancelled,
            cancellationToken
        );

        return new ListSalesResult
        {
            Items = _mapper.Map<List<ListSalesResultItem>>(sales),
            TotalCount = totalCount,
            CurrentPage = query.Page,
            PageSize = query.Size
        };
    }
}
