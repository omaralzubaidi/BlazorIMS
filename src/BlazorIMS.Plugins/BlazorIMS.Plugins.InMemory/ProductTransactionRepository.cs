using System;
using System.Net.NetworkInformation;
using BlazorIMS.CoreBusiness;
using BlazorIMS.UseCases.PluginsInterfaces;

namespace BlazorIMS.Plugins.InMemory;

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
            ProductId = product.ProductId,
            ActivityType = ProductTransactionType.SellProduct, 
            QuantityBefore = product.Quantity,
            TransactionDate = DateTime.Now,
            QuantityAfter = product.Quantity - quantity,
            DoneBy = doneBy, 
            UnitPrice = price
        });
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<ProductTransaction>> GetProductTransactionAsync(string productName, DateTime? dateFrom, DateTime? datoTo, ProductTransactionType? transactionType)
    {
        var products = (await this.productRepository.GetProductsByNameAsync(string.Empty)).ToList();
        foreach(var p in _productTransactions)
        {
           Console.WriteLine($"pt  = {p.product.ProductName}, {p.ActivityType}");
        }
        var query = from pt in this._productTransactions
                    join prd in products on pt.ProductId equals prd.ProductId
                    where(
                        (string.IsNullOrWhiteSpace(productName) || prd.ProductName.Contains(productName, StringComparison.OrdinalIgnoreCase))&&
                        (!dateFrom.HasValue || pt.TransactionDate >= dateFrom)&&
                        (!datoTo.HasValue || pt.TransactionDate <= datoTo)&&
                        (!transactionType.HasValue || pt.ActivityType == transactionType)
                    )
                    select new ProductTransaction()
                    {
                       product = prd,
                       ProductTransactionId = pt.ProductTransactionId,
                       ProductId = pt.ProductId,
                       ProductionNumber = pt.ProductionNumber,
                       SONumber = pt.SONumber,
                       ActivityType = pt.ActivityType,
                       QuantityBefore = pt.QuantityBefore, 
                       TransactionDate = pt.TransactionDate,
                       QuantityAfter = pt.QuantityAfter,
                       DoneBy = pt.DoneBy, 
                       UnitPrice = pt.UnitPrice
                    };
                            Console.WriteLine($"pt  = {query.Count()}");
        return query; 
    }
}
