using System;
using System.Net.NetworkInformation;
using BlazorIMS.CoreBusiness;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BlazorIMS.Plugins.EFCoreSqlServer;

public class IMSContext : DbContext
{
    public IMSContext(DbContextOptions<IMSContext> options): base (options)
    {
        
    }
    public DbSet<Inventory>? inventories{get; set;}
    public DbSet<Product>? products{get; set;}
    public DbSet<ProductInventory>? productInventories{get; set;}
    public DbSet<InventoryTransaction>? inventoryTransactions{get; set;}
    public DbSet<ProductTransaction>? productTransactions{get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductInventory>()
        .HasKey(pi => new {pi.InventoryId, pi.ProductId});
        
        modelBuilder.Entity<ProductInventory>()
        .HasOne(pi => pi.Inventory)
        .WithMany(i => i.productInventories)
        .HasForeignKey(pi => pi.InventoryId);

        modelBuilder.Entity<ProductInventory>()
        .HasOne(pi => pi.Product)
        .WithMany(p => p.productInventories)
        .HasForeignKey(pi => pi.ProductId);
        
        modelBuilder.Entity<Inventory>().HasData(
                new Inventory { InventoryId = 1, InventoryName = "Bike Seat", Quantity = 10, Price = 2 },
                new Inventory { InventoryId = 2, InventoryName = "Bike Body", Quantity = 10, Price = 15 },
                new Inventory { InventoryId = 3, InventoryName = "Bike Wheel", Quantity = 20, Price = 8 },
                new Inventory { InventoryId = 4, InventoryName = "Bike Pedal", Quantity = 20, Price = 1 }
        );

        modelBuilder.Entity<Product>().HasData(
                new Product() { ProductId = 1, ProductName = "Bike", Quantity = 10, Price = 150 },
                new Product() { ProductId = 2, ProductName = "Car", Quantity = 5, Price = 25000 }
        );

        modelBuilder.Entity<ProductInventory>().HasData(
                new ProductInventory { ProductId = 1, InventoryId = 1, InventoryQuantity = 1 }, // seat
                new ProductInventory { ProductId = 1, InventoryId = 2, InventoryQuantity = 1 }, // body
                new ProductInventory { ProductId = 1, InventoryId = 3, InventoryQuantity = 2 }, //wheels
                new ProductInventory { ProductId = 1, InventoryId = 4, InventoryQuantity = 2 } //pedal
        );
    }
}
