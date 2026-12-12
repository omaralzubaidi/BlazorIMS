using System;
using BlazorIMS.CoreBusiness;
using BlazorIMS.UseCases.PluginsInterfaces;
using Microsoft.EntityFrameworkCore;

namespace BlazorIMS.Plugins.EFCoreSqlServer;

public class ProductTransactionEFCoreRepository : IProductTransactionRepository
{
    private readonly IDbContextFactory<IMSContext> dbContextFactory;
    private readonly IProductRepository? productRepository;
    private readonly IInventoryRepository? inventoryRepository;
    private readonly IInventoryTransactionRepository? inventoryTransactionRepository;

    public ProductTransactionEFCoreRepository(IDbContextFactory<IMSContext> dbContextFactory, IProductRepository productRepository, IInventoryTransactionRepository? inventoryTransactionRepository, IInventoryRepository inventoryRepository)
    {
        this.dbContextFactory = dbContextFactory;
        this.productRepository = productRepository;
        this.inventoryRepository = inventoryRepository;
        this.inventoryTransactionRepository = inventoryTransactionRepository;
    }
    public async Task ProduceAsync(string productionNumber, Product product, int quantity, string doneBy)
    {
        using var db = this.dbContextFactory.CreateDbContext();

        var prod = await this.productRepository.GetProductsByIdAsync(product.ProductId);
        if(prod is not null && prod.productInventories is not null && prod.productInventories.Count > 0)
        {
            foreach(var pi in prod.productInventories)
            {
                if(pi.Inventory is not null)
                {
                    await this.inventoryTransactionRepository.ProduceAsync
                    (
                        productionNumber, 
                        pi.Inventory, 
                        pi.InventoryQuantity * quantity,
                        doneBy, 
                        -1
                    );
                    
                    var inv = await this.inventoryRepository.GetInventoriesByIdAsync(pi.InventoryId);
                    inv.Quantity -= pi.InventoryQuantity * quantity;
                    await this.inventoryRepository.UpdateInventoryAsync(inv);
                }
            }
        }
        db.productTransactions.Add(new ProductTransaction()
        {
               ProductionNumber = productionNumber,
               product = product, 
               ProductId = product.ProductId,
               ActivityType = ProductTransactionType.ProduceProduct,
               QuantityBefore = product.Quantity,
               TransactionDate = DateTime.Now,
               QuantityAfter = product.Quantity + quantity,
               DoneBy = doneBy 
        });
        await db.SaveChangesAsync();
    }

    public async Task SellAsync(string salesOrderNumber, Product product, int quantity, string doneBy, double price)
    {
        using var db = this.dbContextFactory.CreateDbContext();
        db.productTransactions.Add(new ProductTransaction()
        {
            SONumber = salesOrderNumber, 
            product = product,
            ProductId = product.ProductId,
            ActivityType = ProductTransactionType.SellProduct, 
            QuantityBefore = product.Quantity,
            TransactionDate = DateTime.Now,
            QuantityAfter = product.Quantity - quantity,
            DoneBy = doneBy, 
            UnitPrice = price
        });
        await db.SaveChangesAsync();
    }

    public async Task<IEnumerable<ProductTransaction>> GetProductTransactionAsync(string productName, DateTime? dateFrom, DateTime? datoTo, ProductTransactionType? transactionType)
    {
        using var db = this.dbContextFactory.CreateDbContext();

        var products = (await this.productRepository.GetProductsByNameAsync(string.Empty)).ToList();
        var query = from pt in db.productTransactions
                    join prd in products on pt.ProductId equals prd.ProductId
                    where(
                        (string.IsNullOrWhiteSpace(productName) || prd.ProductName.Contains(productName, StringComparison.OrdinalIgnoreCase))&&
                        (!dateFrom.HasValue || pt.TransactionDate >= dateFrom)&&
                        (!datoTo.HasValue || pt.TransactionDate <= datoTo)&&
                        (!transactionType.HasValue || pt.ActivityType == transactionType)
                    )
                    select pt;
        return await query.Include(pt => pt.product).ToListAsync(); 
    }
}
