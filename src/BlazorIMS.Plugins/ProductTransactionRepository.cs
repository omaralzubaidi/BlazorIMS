using System;
using System.Net.NetworkInformation;
using BlazorIMS.CoreBusiness;
using BlazorIMS.UseCases.PluginsInterfaces;

namespace BlazorIMS.Plugins;

public class ProductTransactionRepository : IProductTransactionRepository
{
    private List<ProductTransaction> _productTransactions = new List<ProductTransaction>();
    private readonly IProductRepository? productRepository;
    private readonly IInventoryRepository? inventoryRepository;
    private readonly IInventoryTransactionRepository? inventoryTransactionRepository;

    public ProductTransactionRepository(IProductRepository productRepository, IInventoryTransactionRepository? inventoryTransactionRepository, IInventoryRepository inventoryRepository)
    {
        this.productRepository = productRepository;
        this.inventoryRepository = inventoryRepository;
        this.inventoryTransactionRepository = inventoryTransactionRepository;
    }
    public async Task ProduceAsync(string productionNumber, Product product, int quantity, string doneBy)
    {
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
            this._productTransactions.Add(new ProductTransaction()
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
        }

    }

    public Task SellAsync(string salesOrderNumber, Product product, int quantity, string doneBy, double price)
    {
        _productTransactions.Add(new ProductTransaction()
        {
            SONumber = salesOrderNumber, 
            product = product,
            ActivityType = ProductTransactionType.SellProduct, 
            QuantityBefore = product.Quantity,
            TransactionDate = DateTime.Now,
            QuantityAfter = product.Quantity + quantity,
            DoneBy = doneBy, 
            UnitPrice = price
        });
        return Task.CompletedTask;
    }
}
