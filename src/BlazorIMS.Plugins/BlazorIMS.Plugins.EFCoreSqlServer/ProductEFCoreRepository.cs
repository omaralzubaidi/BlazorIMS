using System;
using System.Net.NetworkInformation;
using System.Reflection;
using BlazorIMS.CoreBusiness;
using BlazorIMS.UseCases.PluginsInterfaces;
using Microsoft.EntityFrameworkCore;

namespace BlazorIMS.Plugins.EFCoreSqlServer;

public class ProductEFCoreRepository : IProductRepository
{
    private readonly IDbContextFactory<IMSContext> dbContextFactory;
    public ProductEFCoreRepository(IDbContextFactory<IMSContext> dbContextFactory)
    {
        this.dbContextFactory = dbContextFactory;
    }
    public async Task AddProductAsync(Product product)
    {
        using var db = this.dbContextFactory.CreateDbContext();
        db.products?.Add(product);
        FlagInventoryUnchanged(db, product);
        await db.SaveChangesAsync();      
    }

    public async Task DeleteProductAsync(int productId)
    {
        using var db = this.dbContextFactory.CreateDbContext();
        var prod = db.products?.Find(productId);
        if(prod is null) return;

        db.products?.Remove(prod);
        await db.SaveChangesAsync();    
    }

    public async Task<Product> GetProductsByIdAsync(int productId)
    {
        using var db = this.dbContextFactory.CreateDbContext();
        var prod = await db.products.Include(p => p.productInventories).ThenInclude(pi => pi.Inventory).FirstOrDefaultAsync(p => p.ProductId == productId);
        if(prod is not null) return prod;

        return new Product();    
    }

    public async Task<IEnumerable<Product>> GetProductsByNameAsync(string name)
    {
        using var db = this.dbContextFactory.CreateDbContext();
        return await db.products.Where(p => p.ProductName.ToLower().IndexOf(name.ToLower()) >= 0).ToListAsync(); 
    }

    public async Task UpdateProductAsync(Product product)
    {
        using var db = this.dbContextFactory.CreateDbContext();
        var prod = await db.products?.Include(p => p.productInventories).FirstOrDefaultAsync(p => p.ProductId == product.ProductId);
        if(prod is not null)
        {
          prod.ProductName = product.ProductName;
          prod.Quantity = product.Quantity;
          prod.Price = product.Price;
          prod.productInventories = product.productInventories;
          FlagInventoryUnchanged(db, prod);

          await db.SaveChangesAsync();      
        };     
    }

    private void FlagInventoryUnchanged(IMSContext iMSContext, Product product)
    {
        if(product.productInventories is not null && product.productInventories.Count > 0)
        {
            foreach(var pi in product.productInventories)
            {
                if(pi.Inventory is not null)
                {
                    iMSContext.Entry(pi.Inventory).State = EntityState.Unchanged;
                }
            }
        }
    }
}
