using AutoMapper;
using MediatR;
using FluentValidation;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

public class UpdateSaleHandler : IRequestHandler<UpdateSaleCommand, UpdateSaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateSaleHandler> _logger;

    public UpdateSaleHandler(ISaleRepository saleRepository, IMapper mapper, ILogger<UpdateSaleHandler> logger)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<UpdateSaleResult> Handle(UpdateSaleCommand command, CancellationToken cancellationToken)
    {
        var validator = new UpdateSaleCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var sale = await _saleRepository.GetByIdAsync(command.Id, cancellationToken);
        if (sale == null)
            throw new KeyNotFoundException($"Sale with ID {command.Id} was not found.");

        if (sale.IsCancelled && !command.IsCancelled)
            throw new InvalidOperationException("Cannot modify a cancelled sale.");

        sale.UpdateCustomerAndBranch(
            command.CustomerId,
            command.CustomerName,
            command.BranchId,
            command.BranchName
        );

        var itemsCancelled = new List<Guid>();

        var commandItemDict = command.Items.ToDictionary(i => i.ProductId);
        var currentItemsDict = sale.Items.ToDictionary(i => i.ProductId);

        foreach (var currentItem in sale.Items)
        {
            if (!currentItem.IsCancelled && !commandItemDict.ContainsKey(currentItem.ProductId))
            {
                sale.CancelItem(currentItem.ProductId);
                itemsCancelled.Add(currentItem.ProductId);
            }
        }

        foreach (var cmdItem in command.Items)
        {
            if (currentItemsDict.TryGetValue(cmdItem.ProductId, out var existingItem))
            {
                if (cmdItem.IsCancelled && !existingItem.IsCancelled)
                {
                    sale.CancelItem(cmdItem.ProductId);
                    itemsCancelled.Add(cmdItem.ProductId);
                }
                else if (!existingItem.IsCancelled)
                {
                    sale.UpdateItem(cmdItem.ProductId, cmdItem.Quantity, cmdItem.UnitPrice);
                }
            }
            else
            {
                if (!cmdItem.IsCancelled)
                {
                    sale.AddItem(cmdItem.ProductId, cmdItem.ProductName, cmdItem.Quantity, cmdItem.UnitPrice);
                }
            }
        }

        var justCancelled = false;
        if (command.IsCancelled && !sale.IsCancelled)
        {
            sale.Cancel();
            justCancelled = true;
        }

        var updatedSale = await _saleRepository.UpdateAsync(sale, cancellationToken);

        foreach (var prodId in itemsCancelled)
        {
            _logger.LogInformation("Event Published: ItemCancelled. SaleId: {SaleId}, ProductId: {ProductId}", sale.Id, prodId);
        }

        if (justCancelled)
        {
            _logger.LogInformation("Event Published: SaleCancelled. SaleId: {SaleId}", sale.Id);
        }

        var jsonSale = JsonSerializer.Serialize(updatedSale, new JsonSerializerOptions { WriteIndented = false });
        _logger.LogInformation("Event Published: SaleModified. SaleDetails: {Sale}", jsonSale);

        return _mapper.Map<UpdateSaleResult>(updatedSale);
    }
}
