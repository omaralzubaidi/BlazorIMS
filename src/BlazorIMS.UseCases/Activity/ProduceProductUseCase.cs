using System;
using BlazorIMS.CoreBusiness;
using BlazorIMS.UseCases.Activity.Interfaces;
using BlazorIMS.UseCases.PluginsInterfaces;

namespace BlazorIMS.UseCases.Activity;

public class ProduceProductUseCase : IProduceProductUseCase
{
    private readonly IProductTransactionRepository productTransactionRepository;
    private readonly IProductRepository productRepository;

    public ProduceProductUseCase(IProductTransactionRepository productTransactionRepository, IProductRepository productRepository)
    {
        this.productTransactionRepository = productTransactionRepository;
        this.productRepository = productRepository;
    }

    public async Task ExecuteAsync(string productionNumber, Product product, int quantity, string doneBy)
    {
        await this.productTransactionRepository.ProduceAsync(productionNumber, product, quantity, doneBy);

        product.Quantity += quantity;
        await this.productRepository.UpdateProductAsync(product);
    }
}

