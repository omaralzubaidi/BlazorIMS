using System;
using BlazorIMS.CoreBusiness;

namespace BlazorIMS.UseCases.Activity.Interfaces;

public interface ISellProductUseCase
{
    Task ExecuteAsync(string salesOrderNumber, Product product, int quantity, string doneBy, double price);
}
