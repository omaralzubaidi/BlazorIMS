using System;
using System.ComponentModel.DataAnnotations;
using BlazorIMS.CoreBusiness;
using BlazorIMS.WebApp.ViewModelsValidations;
using Microsoft.AspNetCore.Mvc;

namespace BlazorIMS.WebApp.ViewModels;

public class ProduceViewModel
{
   [Required]
   public string ProductionNumber{get; set;} = string.Empty;
   [Required]
   [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = "You have to select a product.")]
   public int ProductId{get; set;}
   [Required]
   [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = "Quantity has to qreater or equal to 1.")]
   [Produce_EnsureEnoughInventoryQuantity]
   public int QuantityToProduce{get; set;}
   public Product? product{get; set;} 
}
