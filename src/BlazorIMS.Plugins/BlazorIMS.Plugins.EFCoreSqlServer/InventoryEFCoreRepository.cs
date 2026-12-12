using System;
using BlazorIMS.CoreBusiness;
using BlazorIMS.UseCases.PluginsInterfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace BlazorIMS.Plugins.EFCoreSqlServer;

public class InventoryEFCoreRepository : IInventoryRepository
{
    private readonly IDbContextFactory<IMSContext> dbContextFactory;
    public InventoryEFCoreRepository(IDbContextFactory<IMSContext> dbContextFactory)
    {
        this.dbContextFactory = dbContextFactory;
    }
    public async Task AddInventoryAsync(Inventory inventory)
    {
        using var db = this.dbContextFactory.CreateDbContext();
        db.inventories?.Add(inventory);

        await db.SaveChangesAsync();    
    }

    public async Task DeleteInventoryAsync(int inventoryId)
    {
        using var db = this.dbContextFactory.CreateDbContext();
        var inv = db.inventories?.Find(inventoryId);
        if(inv is null) return;

        db.inventories?.Remove(inv);
        await db.SaveChangesAsync();
    }

    public async Task<Inventory> GetInventoriesByIdAsync(int inventoryId)
    {
        using var db = this.dbContextFactory.CreateDbContext();
        var inv = await db.inventories.FindAsync(inventoryId);
        if(inv is not null) return inv;

        return new Inventory();
    }

    public async Task<IEnumerable<Inventory>> GetInventoriesByNameAsync(string name)
    {
        using var db = this.dbContextFactory.CreateDbContext();
        return await db.inventories.Where(i => i.InventoryName.ToLower().IndexOf(name.ToLower()) >= 0).ToListAsync();    
    }

    public async Task UpdateInventoryAsync(Inventory inventory)
    {
        using var db = this.dbContextFactory.CreateDbContext();
        var inv = db.inventories?.Find(inventory.InventoryId);
        if(inv is not null)
        {
          inv.InventoryName = inventory.InventoryName;
          inv.Quantity = inventory.Quantity;
          inv.Price = inventory.Price;
          await db.SaveChangesAsync();      
        };  
    }
}
