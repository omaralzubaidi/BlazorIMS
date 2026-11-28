using System;
using System.ComponentModel.DataAnnotations;

namespace BlazorIMS.CoreBusiness;

public class InventoryTransaction
{
    public int InventoryTransactionID{get; set;}
    public string PONumber{get; set;} = string.Empty;
    public string? ProductionNumber{get; set;} = string.Empty;

    [Required]
    public int InventoryId{get; set;}
    [Required]
    public InventoryTransactionType ActivityType;
    [Required]
    public int QuantityBefore{get; set;}
    [Required]
    public DateTime TransactionDate{get; set;}
    [Required]
    public int QuantityAfter{get; set;}
    public double UnitPrice{get; set;}
    [Required]
    public string DoneBy{get; set;} = string.Empty;
    public Inventory? Inventory{get; set;}
}
