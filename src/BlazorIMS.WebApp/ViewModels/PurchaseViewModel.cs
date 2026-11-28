using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorIMS.WebApp.ViewModels;

public class PurchaseViewModel
{
   [Required]
   public string PONumber{get; set;} = string.Empty;
   [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = "You have to select an inventory.")]
   public int InventoryId{get; set;}
   [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = "Quantity has to qreater or equal to 1.")]
   public int QuantityToPurchase{get; set;}
   public double InventoryPrice{get; set;}
}
