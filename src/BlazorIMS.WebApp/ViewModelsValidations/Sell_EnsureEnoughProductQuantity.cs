using System;
using System.ComponentModel.DataAnnotations;
using BlazorIMS.WebApp.ViewModels;

namespace BlazorIMS.WebApp.ViewModelsValidations;

public class Sell_EnsureEnoughProductQuantity : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var sellViewModel = validationContext.ObjectInstance as SellViewModel;
        if(sellViewModel is not null && sellViewModel.Product is not null)
        {
            if(sellViewModel.Product.Quantity < sellViewModel.QuantityToSell)
            {
                return new ValidationResult($"There isn't enough product. There is only {sellViewModel.Product.Quantity} in the warehouse.", new List<string>(){validationContext.MemberName?? string.Empty});
            }
        }
        return ValidationResult.Success;
    }
}
