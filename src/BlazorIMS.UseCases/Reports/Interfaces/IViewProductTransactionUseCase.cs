using System;
using BlazorIMS.CoreBusiness;

namespace BlazorIMS.UseCases.Reports.Interfaces;

public interface IViewProductTransactionUseCase
{
    Task<IEnumerable<ProductTransaction>> ExecuteAsync(string productName, DateTime? dateFrom, DateTime? datoTo, ProductTransactionType? transactionType);
}
