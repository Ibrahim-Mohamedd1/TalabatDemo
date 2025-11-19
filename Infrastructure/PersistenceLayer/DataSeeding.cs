using DomainLayer.Contracts;
using DomainLayer.Models.IdentityModels;
using DomainLayer.Models.OrderModels;
using DomainLayer.Models.ProductModel;
using Microsoft.AspNetCore.Identity;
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
    public class DataSeeding(StoreDbContext _storeDbContext , UserManager<ApplicationUser> _userManager , RoleManager<IdentityRole> _roleManager) : IDataSeeding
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

                if (!_storeDbContext.Set<DeliveryMethod>().Any())
                {
                    var deliveryMethods = File.OpenRead(@"..\Infrastructure\PersistenceLayer\Data\\DataSeed\delivery.json");
                    //Convert String TO C# Object

                    var deliveryMethodsObjs = await JsonSerializer.DeserializeAsync<List<Product>>(deliveryMethods);

                    if (deliveryMethodsObjs is not null && deliveryMethodsObjs.Any())
                    {
                        await _storeDbContext.products.AddRangeAsync(deliveryMethodsObjs);
                    }
                }


                await _storeDbContext.SaveChangesAsync();
            }
            catch (Exception)
            {

                //ToDo
            }



        }

        public async Task IdentityDataSeedAsync()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                if (!_userManager.Users.Any())
                {
                    var user01 = new ApplicationUser()
                    {
                        Email = "omarsoliman@gmail.com",
                        DisplayName = "omar soliman",
                        PhoneNumber = "01027712191",
                        UserName = "omarsoliman"
                    };
                    var user02 = new ApplicationUser()
                    {
                        Email = "salmamohmed@gmail.com",
                        DisplayName = "salma mohamed",
                        PhoneNumber = "01029912191",
                        UserName = "salmamohamed"
                    };

                    await _userManager.CreateAsync(user01, "P@ssw0rd");
                    await _userManager.CreateAsync(user02, "P@ssw0rd");

                    await _userManager.AddToRoleAsync(user01, "Admin");
                    await _userManager.AddToRoleAsync(user02, "SuperAdmin");
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
