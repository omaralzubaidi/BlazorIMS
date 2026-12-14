using BlazorIMS.Plugins.EFCoreSqlServer;
using BlazorIMS.Plugins.InMemory;
using BlazorIMS.UseCases.Activity;
using BlazorIMS.UseCases.Activity.Interfaces;
using BlazorIMS.UseCases.Inventories;
using BlazorIMS.UseCases.Inventories.interfaces;
using BlazorIMS.UseCases.PluginsInterfaces;
using BlazorIMS.UseCases.Products;
using BlazorIMS.UseCases.Products.interfaces;
using BlazorIMS.UseCases.Reports;
using BlazorIMS.UseCases.Reports.Interfaces;
using BlazorIMS.WebApp.Components;
using Microsoft.EntityFrameworkCore;
using BlazorIMS.WebApp.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

if(builder.Environment.IsEnvironment("Testing"))
{
   builder.WebHost.UseStaticWebAssets();
   builder.Services.AddSingleton<IInventoryRepository, InventoryRepository>();
   builder.Services.AddSingleton<IProductRepository, ProductRepository>();
   builder.Services.AddSingleton<IInventoryTransactionRepository, InventoryTransactionRepository>();
   builder.Services.AddSingleton<IProductTransactionRepository, ProductTransactionRepository>();
}
else
{
   builder.Services.AddDbContextFactory<IMSContext>(
      option => option.UseSqlServer(builder.Configuration.GetConnectionString("IMSDatabase"))
   );
   builder.Services.AddTransient<IInventoryRepository, InventoryEFCoreRepository>();
   builder.Services.AddTransient<IProductRepository, ProductEFCoreRepository>();
   builder.Services.AddTransient<IInventoryTransactionRepository, InventoryTransactionEFCoreRepository>();
   builder.Services.AddTransient<IProductTransactionRepository, ProductTransactionEFCoreRepository>();
}

builder.Services.AddDbContextFactory<AccountContext>(
   option => option.UseSqlServer(builder.Configuration.GetConnectionString("AccountDatabase"))
);
builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false).AddEntityFrameworkStores<AccountContext>();


builder.Services.AddTransient<IViewInventoriesByNameUseCase, ViewInventoriesByNameUseCase>();
builder.Services.AddTransient<IAddInventoryUseCase, AddInventoryUseCase>();
builder.Services.AddTransient<IEditInventoryUseCase, EditInventoryUseCase>();
builder.Services.AddTransient<IViewInventoryByIdUseCase, ViewInventoryByIdUseCase>();
builder.Services.AddTransient<IDeleteInventoryUseCase, DeleteInventoryUseCase>();

builder.Services.AddTransient<IViewProductsByNameUseCase, ViewProductsByNameUseCase>();
builder.Services.AddTransient<IAddProductUseCase, AddProductUseCase>();
builder.Services.AddTransient<IEditProductUseCase, EditProductUseCase>();
builder.Services.AddTransient<IViewProductByIdUseCase, ViewProductByIdUseCase>();
builder.Services.AddTransient<IDeleteProductUseCase, DeleteProductUseCase>();

builder.Services.AddTransient<IPurchaseInventoryUseCase, PurchaseInventoryUseCase>();
builder.Services.AddTransient<IProduceProductUseCase, ProduceProductUseCase>();
builder.Services.AddTransient<ISellProductUseCase, SellProductUseCase>();

builder.Services.AddTransient<IViewInventoryTransactionUseCase, ViewInventoryTransactionUseCase>();
builder.Services.AddTransient<IViewProductTransactionUseCase, ViewProductTransactionUseCase>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
