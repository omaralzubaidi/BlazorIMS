using System;
using BlazorIMS.CoreBusiness;

namespace BlazorIMS.UseCases.PluginsInterfaces;

public interface IInventoryTransactionRepository
{
    Task PurchaseAsync(string pONumber, Inventory inventory, int quantity, string doneBy, double unitPrice);
    Task ProduceAsync(string productionNumber, Inventory inventory, int quantity, string doneBy, double price);
    Task<IEnumerable<InventoryTransaction>>GetInvnetoryTransactionAsync(string inventoryName, DateTime? dateFrom, DateTime? datoTo, InventoryTransactionType? transactionType);
}
