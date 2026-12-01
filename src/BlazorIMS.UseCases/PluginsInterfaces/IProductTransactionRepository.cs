using System;
using BlazorIMS.CoreBusiness;

namespace BlazorIMS.UseCases.PluginsInterfaces;

public interface IProductTransactionRepository
{
    Task ProduceAsync(string productionNumber, Product product, int quantity, string doneBy);
    Task SellAsync(string salesOrderNumber, Product product, int quantity, string doneBy, double price);
}
