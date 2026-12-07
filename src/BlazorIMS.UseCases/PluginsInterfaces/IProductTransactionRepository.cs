using System;
using BlazorIMS.CoreBusiness;

namespace BlazorIMS.UseCases.PluginsInterfaces;

public interface IProductTransactionRepository
{
    Task<IEnumerable<ProductTransaction>> GetProductTransactionAsync(string productName, DateTime? dateFrom, DateTime? datoTo, ProductTransactionType? transactionType);
    Task ProduceAsync(string productionNumber, Product product, int quantity, string doneBy);
    Task SellAsync(string salesOrderNumber, Product product, int quantity, string doneBy, double price);
}
