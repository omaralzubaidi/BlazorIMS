using System;
using BlazorIMS.CoreBusiness;
using BlazorIMS.UseCases.Activity.Interfaces;
using BlazorIMS.UseCases.PluginsInterfaces;

namespace BlazorIMS.UseCases.Activity;

public class SellProductUseCase : ISellProductUseCase
{
    private readonly IProductRepository productRepository;
    private readonly IProductTransactionRepository productTransactionRepository;

    public SellProductUseCase(IProductRepository productRepository, IProductTransactionRepository productTransactionRepository)
    {
        this.productRepository = productRepository;
        this.productTransactionRepository = productTransactionRepository;
    }

    public async Task ExecuteAsync(string salesOrderNumber, Product product, int quantity, string doneBy, double price)
    {
        await this.productTransactionRepository.SellAsync(salesOrderNumber, product, quantity, doneBy, price);

        product.Quantity -= quantity;
        await this.productRepository.UpdateProductAsync(product);
    }
}
