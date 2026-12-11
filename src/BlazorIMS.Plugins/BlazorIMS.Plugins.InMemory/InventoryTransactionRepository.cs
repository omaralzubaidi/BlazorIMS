using System;
using BlazorIMS.CoreBusiness;
using BlazorIMS.UseCases.PluginsInterfaces;

namespace BlazorIMS.Plugins.InMemory;

public class InventoryTransactionRepository : IInventoryTransactionRepository
{
    private List<InventoryTransaction> _inventoryTransactions = new List<InventoryTransaction>();

    private readonly IInventoryRepository inventoryRepository;
    public InventoryTransactionRepository(IInventoryRepository inventoryRepository)
    {
        this.inventoryRepository = inventoryRepository;
    }
    public Task PurchaseAsync(string poNumber, Inventory inventory, int quantity, string doneBy, double unitPrice)
    {
        int maxId = 1;
        if(_inventoryTransactions.Count > 0)
        {
          maxId = _inventoryTransactions.Max(it => it.InventoryTransactionID) + 1;
        }

       _inventoryTransactions.Add(new InventoryTransaction
       {
           InventoryTransactionID = maxId, 
           InventoryId = inventory.InventoryId,
           ActivityType = InventoryTransactionType.InventoryPurchase,
           PONumber = poNumber,
           QuantityBefore = inventory.Quantity,
           QuantityAfter = inventory.Quantity + quantity,
           UnitPrice = unitPrice,
           TransactionDate = DateTime.Now,
           DoneBy = doneBy,
           Inventory = inventory
       });
       return Task.CompletedTask;
    }

    public Task ProduceAsync(string productionNumber, Inventory inventory, int quantityToConsume, string doneBy, double price)
    {
        int maxId = 1;
        if(_inventoryTransactions.Count > 0)
        {
          maxId = _inventoryTransactions.Max(it => it.InventoryTransactionID) + 1;
        }
        _inventoryTransactions.Add(new InventoryTransaction
       {
           InventoryTransactionID = maxId, 
           InventoryId = inventory.InventoryId,
           ActivityType = InventoryTransactionType.ProduceProuduct,
           QuantityBefore = inventory.Quantity,
           QuantityAfter = inventory.Quantity - quantityToConsume,
           UnitPrice = price,
           TransactionDate = DateTime.Now,
           DoneBy = doneBy,
           Inventory = inventory
       });
       return Task.CompletedTask;
    }

    public async Task<IEnumerable<InventoryTransaction>> GetInvnetoryTransactionAsync(string inventoryName, DateTime? dateFrom, DateTime? datoTo, InventoryTransactionType? transactionType)
    {
        var inventories = (await this.inventoryRepository.GetInventoriesByNameAsync(string.Empty)).ToList();

        var query = from it in this._inventoryTransactions
                    join inv in inventories on it.InventoryId equals inv.InventoryId
                    where(
                        (string.IsNullOrWhiteSpace(inventoryName) || inv.InventoryName.Contains(inventoryName, StringComparison.OrdinalIgnoreCase))&&
                        (!dateFrom.HasValue || it.TransactionDate >= dateFrom)&&
                        (!datoTo.HasValue || it.TransactionDate <= datoTo)&&
                        (!transactionType.HasValue || it.ActivityType == transactionType)
                    )
                    select new InventoryTransaction()
                    {
                       Inventory = inv,
                       InventoryTransactionID = it.InventoryTransactionID,
                       InventoryId = it.InventoryId,
                       PONumber = it.PONumber,
                       ActivityType = it.ActivityType,
                       QuantityBefore = it.QuantityBefore, 
                       TransactionDate = it.TransactionDate,
                       QuantityAfter = it.QuantityAfter,
                       DoneBy = it.DoneBy, 
                       UnitPrice = it.UnitPrice
                    };
        return query;            
    }
}
