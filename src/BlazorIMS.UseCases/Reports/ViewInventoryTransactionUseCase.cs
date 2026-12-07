using System;
using BlazorIMS.CoreBusiness;
using BlazorIMS.UseCases.Reports.Interfaces;
using BlazorIMS.UseCases.Activity;
using BlazorIMS.UseCases.PluginsInterfaces;

namespace BlazorIMS.UseCases.Reports;

public class ViewInventoryTransactionUseCase : IViewInventoryTransactionUseCase
{
    private readonly IInventoryTransactionRepository inventoryTransactionRepository;
    public ViewInventoryTransactionUseCase(IInventoryTransactionRepository inventoryTransactionRepository)
    {
        this.inventoryTransactionRepository = inventoryTransactionRepository;
    }

    public async Task<IEnumerable<InventoryTransaction>> ExecuteAsync(string inventoryName, DateTime? dateFrom, DateTime? datoTo, InventoryTransactionType? transactionType)
    {
        if (datoTo.HasValue) datoTo = datoTo.Value.AddDays(1);
        return await this.inventoryTransactionRepository.GetInvnetoryTransactionAsync(inventoryName, dateFrom, datoTo, transactionType);
    }
}
