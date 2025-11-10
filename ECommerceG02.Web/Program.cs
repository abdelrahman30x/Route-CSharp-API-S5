
using ECommerceG02.Abstractions.Services;
using ECommerceG02.Domian.Contacts;
using ECommerceG02.Domian.Contacts.Repos;
using ECommerceG02.Domian.Contacts.UOW;
using ECommerceG02.Presistence.Contexts;
using ECommerceG02.Presistence.Identity.Models;
using ECommerceG02.Presistence.Repos;
using ECommerceG02.Presistence.Seed;
using ECommerceG02.Presistence.UOW;
using ECommerceG02.Services.MappingProfiles;
using ECommerceG02.Services.Services;
using ECommerceG02.Shared.ErrorModels;
using ECommerceG02.Web.CustomMiddlewares;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace ECommerceG02.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefualtConnection"));
            }

           );
            builder.Services.AddDbContext<StoreIdentityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            }
            );

            builder.Services.AddScoped<IDataSeed, DataSeed>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IManagerServices, ManagerServices>();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<StoreIdentityDbContext>();
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = actionContext =>
                {
                    var errors = actionContext.ModelState
                        .Where(e => e.Value.Errors.Count > 0)
                        .Select(e => new Shared.ErrorModels.ValidationError
                        {
                            Field = e.Key,
                            Errors = e.Value.Errors.Select(er => er.ErrorMessage)
                        });
                    var Respone = new ValidationErrorToReturn()
                    {
                        Errors = errors
                    };
                    return new BadRequestObjectResult(Respone);
                };
            });
            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddSingleton<IConnectionMultiplexer>(c =>
            {
                var configuration = ConfigurationOptions.Parse(builder.Configuration.GetConnectionString("RedisConnection"), true);
                return ConnectionMultiplexer.Connect(configuration);
            });
            builder.Services.AddAutoMapper(p => p.AddProfile(new ProjectProfile()));
            builder.Services.AddTransient<ProductResolver>();


            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();
            app.UseMiddleware<CustomExceptionMiddleware>();
            var scoped = app.Services.CreateScope();
            var ObjectDataSeeding = scoped.ServiceProvider.GetRequiredService<IDataSeed>();
            ObjectDataSeeding.DataSeedingAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
