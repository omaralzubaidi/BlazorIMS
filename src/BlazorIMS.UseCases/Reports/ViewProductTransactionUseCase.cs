using System;
using BlazorIMS.CoreBusiness;
using BlazorIMS.UseCases.Reports.Interfaces;
using BlazorIMS.UseCases.Activity;
using BlazorIMS.UseCases.PluginsInterfaces;

namespace BlazorIMS.UseCases.Reports;

public class ViewProductTransactionUseCase : IViewProductTransactionUseCase
{
    private readonly IProductTransactionRepository productTransactionRepository;
    public ViewProductTransactionUseCase(IProductTransactionRepository productTransactionRepository)
    {
        this.productTransactionRepository = productTransactionRepository;
    }

    public async Task<IEnumerable<ProductTransaction>> ExecuteAsync(string productName, DateTime? dateFrom, DateTime? datoTo, ProductTransactionType? transactionType)
    {
        if (datoTo.HasValue) datoTo = datoTo.Value.AddDays(1);
        return await this.productTransactionRepository.GetProductTransactionAsync(productName, dateFrom, datoTo, transactionType);
    }
}
