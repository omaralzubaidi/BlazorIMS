using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorIMS.WebApp.ViewModels;

public class PurchaseViewModel
{
   [Required]
   public string PONumber{get; set;} = string.Empty;
   [Required]
   [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = "You have to select an inventory.")]
   public int InventoryId{get; set;}
   [Required]
   [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = "Qauntity has to be greater or equal to 1.")]
   public int QuantityToPurchase{get; set;}
   public double InventoryPrice{get; set;}
}
