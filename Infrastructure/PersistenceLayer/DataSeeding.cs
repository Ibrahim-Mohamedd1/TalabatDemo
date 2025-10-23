using DomainLayer.Contracts;
using DomainLayer.Models;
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
        public void DataSeed()
        {
            try
            {
                if (_storeDbContext.Database.GetPendingMigrations().Any())
                {
                    _storeDbContext.Database.Migrate();
                }


                //ProductBrands
                if (!_storeDbContext.productBrands.Any())
                {
                    var productBrandsData = File.ReadAllText(@"..\Infrastructure\PersistenceLayer\Data\\DataSeed\brands.json");
                    //Convert String TO C# Object

                    var brands = JsonSerializer.Deserialize<List<ProductBrand>>(productBrandsData);

                    if (brands is not null && brands.Any())
                    {
                        _storeDbContext.productBrands.AddRange(brands);
                    }
                }
                //ProductTyps
                if (!_storeDbContext.productTypes.Any())
                {
                    var productTypesData = File.ReadAllText(@"..\Infrastructure\PersistenceLayer\Data\\DataSeed\types.json");
                    //Convert String TO C# Object

                    var types = JsonSerializer.Deserialize<List<ProductType>>(productTypesData);

                    if (types is not null && types.Any())
                    {
                        _storeDbContext.productTypes.AddRange(types);
                    }
                }
                //Products
                if (!_storeDbContext.products.Any())
                {
                    var productsData = File.ReadAllText(@"..\Infrastructure\PersistenceLayer\Data\\DataSeed\products.json");
                    //Convert String TO C# Object

                    var products = JsonSerializer.Deserialize<List<Product>>(productsData);

                    if (products is not null && products.Any())
                    {
                        _storeDbContext.products.AddRange(products);
                    }
                }
                _storeDbContext.SaveChanges();
            }
            catch (Exception)
            {

                //ToDo
            }



        }
    }
}
