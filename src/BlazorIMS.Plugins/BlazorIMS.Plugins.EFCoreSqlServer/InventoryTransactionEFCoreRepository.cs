using System;
using BlazorIMS.CoreBusiness;
using BlazorIMS.UseCases.PluginsInterfaces;
using Microsoft.EntityFrameworkCore;

namespace BlazorIMS.Plugins.EFCoreSqlServer;

public class InventoryTransactionEFCoreRepository : IInventoryTransactionRepository
{
    private readonly IDbContextFactory<IMSContext> dbContextFactory;
    public InventoryTransactionEFCoreRepository(IDbContextFactory<IMSContext> dbContextFactory)
    {
        this.dbContextFactory = dbContextFactory;
    }
    public async Task PurchaseAsync(string poNumber, Inventory inventory, int quantity, string doneBy, double unitPrice)
    {
       using var db = this.dbContextFactory.CreateDbContext();
       db.inventoryTransactions?.Add(new InventoryTransaction
       {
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
       await db.SaveChangesAsync();
    }

    public async Task ProduceAsync(string productionNumber, Inventory inventory, int quantityToConsume, string doneBy, double price)
    {
        using var db = this.dbContextFactory.CreateDbContext();
       db.inventoryTransactions?.Add(new InventoryTransaction
       {
           InventoryId = inventory.InventoryId,
           ActivityType = InventoryTransactionType.ProduceProuduct,
           QuantityBefore = inventory.Quantity,
           QuantityAfter = inventory.Quantity - quantityToConsume,
           UnitPrice = price,
           TransactionDate = DateTime.Now,
           DoneBy = doneBy,
           Inventory = inventory
       });
       await db.SaveChangesAsync();
    }

    public async Task<IEnumerable<InventoryTransaction>> GetInvnetoryTransactionAsync(string inventoryName, DateTime? dateFrom, DateTime? datoTo, InventoryTransactionType? transactionType)
    {
        using var db = this.dbContextFactory.CreateDbContext();

        var query = from it in db.inventoryTransactions
                    join inv in db.inventories on it.InventoryId equals inv.InventoryId
                    where(
                        (string.IsNullOrWhiteSpace(inventoryName) || inv.InventoryName.Contains(inventoryName, StringComparison.OrdinalIgnoreCase))&&
                        (!dateFrom.HasValue || it.TransactionDate >= dateFrom)&&
                        (!datoTo.HasValue || it.TransactionDate <= datoTo)&&
                        (!transactionType.HasValue || it.ActivityType == transactionType)
                    )
                    select it;
        return await query.Include(it => it.Inventory).ToListAsync();            
    }
}
