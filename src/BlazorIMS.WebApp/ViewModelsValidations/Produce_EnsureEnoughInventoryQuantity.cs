using System;
using System.ComponentModel.DataAnnotations;
using BlazorIMS.WebApp.ViewModels;
using BlazorIMS.CoreBusiness;
using System.Net.NetworkInformation;

namespace BlazorIMS.WebApp.ViewModelsValidations;

public class Produce_EnsureEnoughInventoryQuantity : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var produceViewModel = validationContext.ObjectInstance as ProduceViewModel;
        if(produceViewModel is not null && produceViewModel.product is not null && produceViewModel.product.productInventories is not null)
        {
            foreach(var pi in produceViewModel.product.productInventories)
            {
                if(pi is not null && pi.InventoryQuantity * produceViewModel.QuantityToProduce > pi.Inventory.Quantity)
                {
                    return new ValidationResult($"The inventory ({pi.Inventory.InventoryName}) is not enough to produce {produceViewModel.QuantityToProduce} products", new List<string>(){validationContext.MemberName??string.Empty});
                }
            }
        }
        return ValidationResult.Success;
    } 
}
