using DomainLayer.Contracts;
using DomainLayer.Models.ProductModel;
using Microsoft.EntityFrameworkCore;
using PersistenceLayer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PersistenceLayer
{
    public class DataSeeding(StoreDbContext _storeDbContext) : IDataSeeding
    {
        public async Task DataSeedAsync()
        {
            try
            {
                //Production
                if ((await _storeDbContext.Database.GetPendingMigrationsAsync()).Any())
                {
                   await _storeDbContext.Database.MigrateAsync();
                }


                //ProductBrands
                if (!_storeDbContext.productBrands.Any())
                {
                    //var productBrandsData = await File.ReadAllTextAsync(@"..\Infrastructure\PersistenceLayer\Data\\DataSeed\brands.json");
                    var productBrandsData = File.OpenRead(@"..\Infrastructure\PersistenceLayer\Data\\DataSeed\brands.json");                    //Convert String TO C# Object

                    var brands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(productBrandsData);

                    if (brands is not null && brands.Any())
                    {
                       await _storeDbContext.productBrands.AddRangeAsync(brands);
                    }
                }
                //ProductTyps
                if (!_storeDbContext.productTypes.Any())
                {
                    var productTypesData = File.OpenRead(@"..\Infrastructure\PersistenceLayer\Data\\DataSeed\types.json");
                    //Convert String TO C# Object

                    var types = await JsonSerializer.DeserializeAsync<List<ProductType>>(productTypesData);

                    if (types is not null && types.Any())
                    {
                       await _storeDbContext.productTypes.AddRangeAsync(types);
                    }
                }
                //Products
                if (!_storeDbContext.products.Any())
                {
                    var productsData = File.OpenRead(@"..\Infrastructure\PersistenceLayer\Data\\DataSeed\products.json");
                    //Convert String TO C# Object

                    var products = await JsonSerializer.DeserializeAsync<List<Product>>(productsData);

                    if (products is not null && products.Any())
                    {
                       await _storeDbContext.products.AddRangeAsync(products);
                    }
                }
                
                
               await _storeDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {

                //ToDo
            }



        }
    }
}
