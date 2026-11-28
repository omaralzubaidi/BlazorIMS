using System;
using BlazorIMS.CoreBusiness;

namespace BlazorIMS.UseCases.Activity.Interfaces;

public interface IProduceProductUseCase
{
    Task ExecuteAsync(string productionNumber, Product product, int quantity, string doneBy);
}
