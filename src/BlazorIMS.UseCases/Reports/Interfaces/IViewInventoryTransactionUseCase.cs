using System;
using BlazorIMS.CoreBusiness;

namespace BlazorIMS.UseCases.Reports.Interfaces;

public interface IViewInventoryTransactionUseCase
{
    Task<IEnumerable<InventoryTransaction>> ExecuteAsync(string inventoryName, DateTime? dateFrom, DateTime? datoTo, InventoryTransactionType? transactionType);
}