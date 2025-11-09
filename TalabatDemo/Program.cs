
using DomainLayer.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens.Experimental;
using PersistenceLayer;
using PersistenceLayer.Data;
using PersistenceLayer.Repositories;
using ServiceAbstractionLayer;
using ServicesLayer;
using ServicesLayer.MappingProfiles;
using Shared.ErrorModels;
using TalabatDemo.CustomMiddleWares;
using TalabatDemo.Extentions;
using TalabatDemo.Factories;
using ValidationError = Shared.ErrorModels.ValidationError;

namespace TalabatDemo
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);



            #region Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddSwaggerService();



            #region Register User-Defined Services
            #region MappingRegister
            //builder.Services.AddAutoMapper(p => p.AddProfile(new ProductProfile()));
            //builder.Services.AddAutoMapper(p => p.AddProfiles(new ProductProfile()));
            //builder.Services.AddAutoMapper(typeof(ServiceLayerAssemblyReference).Assembly); //Prev Version 
            #endregion


            builder.Services.AddInfraStructerService(builder.Configuration);
            builder.Services.AddApplicationServices();
            builder.Services.AddWebApplicationServices();
            #endregion


            #endregion

            var app = builder.Build();

            await app.SeedDatabaseAsync();
            
            #region Configure the HTTP request pipeline.

            app.UseCustomExceptionMiddleWare();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            } 
            

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseStaticFiles();
            app.MapControllers();

            app.Run();
            #endregion
        }
    }
}
