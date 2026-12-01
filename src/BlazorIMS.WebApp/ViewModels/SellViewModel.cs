using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using BlazorIMS.CoreBusiness;
using BlazorIMS.WebApp.ViewModelsValidations;

namespace BlazorIMS.WebApp.ViewModels;

public class SellViewModel
{
    [Required]
    public string salesOrderNumber{get; set;} = string.Empty;
    [Required]
    [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = "You have to select a product.")]
    public int ProductId{get; set;}
    [Required]
    [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = "Qauntity has to be greater or equal to 1.")]
    [Sell_EnsureEnoughProductQuantity]
    public int QuantityToSell{get; set;}
    [Range(minimum:0, maximum:int.MaxValue, ErrorMessage = "")]
    public double UnitPrice{get; set;}
    public Product? Product{get; set;}

}
