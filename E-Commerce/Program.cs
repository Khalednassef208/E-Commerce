
using System.Reflection;
using Domain.Concrats;
using E_Commerce.CustomMiddle;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Client;
using Persistence.DbContexts;
using Persistence.Profiles;
using Persistence.Repositories;
using Persistence.Seeding;
using Service;
using Service.Profiles;
using Service_Abstraction;
using StackExchange.Redis;

namespace E_Commerce
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConnectoin"));
            });
            builder.Services.AddSingleton<IConnectionMultiplexer>((options) =>
            {
                return   ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnectionString"));
            });
            //builder.Services.AddScoped<IDataSeedin, DataSeeding>();
            builder.Services.AddScoped<IDataSeeding, DataSeeding>();
            builder.Services.AddScoped<IUnitOfWork, UnitWork>();
            builder.Services.AddAutoMapper(a => a.AddProfile(typeof(ProductProfile)), typeof(OrderProfile));
            //builder.Services.AddAutoMapper(a => a.AddProfiles (new ProductProfile()));
            //builder.Services.AddAutoMapper(a => a.AddProfile(new ProductProfile()));
            //builder.Services.AddAutoMapper(typeof(ProductProfile()), typeof(OrderProfile));
            //builder.Services.AddAutoMapper(Assembly());
			//builder.Services.AddAutoMapper(a => a.AddProfiles(new ProductProfile()), new OrderProfile());
			//builder.Services.AddScoped<IProductService, ProductService>();
			builder.Services.AddScoped<IServiceManager, ServiceManager>();
            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddScoped<IBasketService, BasketService>();  
            builder.Services.AddScoped<ICasheRepository, CasheRepository>();   
            builder.Services.AddScoped<ICasheService, CasheService>();  

            var app = builder.Build();
            
            var Scope = app.Services.CreateScope();
            var ScopeProvider = Scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            ScopeProvider.DataSeed();




            app.UseMiddleware<ExceptionHandlerMiddleWare>();
    
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
