using ECommerceG02.Domian.Contacts;
using ECommerceG02.Domian.Models.Products;
using ECommerceG02.Presistence.Contexts;
using ECommerceG02.Presistence.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerceG02.Presistence.Seed
{
    public class DataSeed : IDataSeed
    {
        private readonly StoreDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DataSeed(
            StoreDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task DataSeedingAsync()
        {
            var PindingMigration = await _context.Database.GetPendingMigrationsAsync();
            if (PindingMigration.Any())
            {
                _context.Database.Migrate();
            }

            if (!_context.ProductBrands.Any())
            {
                var productbrandData = await File.ReadAllTextAsync(@"..\Infrastructure\ECommerceG02.Presistence\Data\brands.json");
                var product_brand = JsonSerializer.Deserialize<List<ProductBrand>>(productbrandData);

                if (product_brand != null && product_brand.Any())
                {
                    _context.ProductBrands.AddRange(product_brand);
                }
            }

            if (!_context.ProductTypes.Any())
            {
                var producttypeData = await File.ReadAllTextAsync(@"..\Infrastructure\ECommerceG02.Presistence\Data\types.json");
                var product_type = JsonSerializer.Deserialize<List<ProductType>>(producttypeData);

                if (product_type != null && product_type.Any())
                {
                    _context.ProductTypes.AddRange(product_type);
                }
            }

            if (!_context.Products.Any())
            {
                var productData = await File.ReadAllTextAsync(@"..\Infrastructure\ECommerceG02.Presistence\Data\products.json");
                var productD = JsonSerializer.Deserialize<List<Product>>(productData);

                if (productD != null && productD.Any())
                {
                    _context.Products.AddRange(productD);
                }
            }
            if (!_roleManager.Roles.Any())
            {
                var roles = new List<IdentityRole>
                {
                    new IdentityRole("SuperAdmin"),
                    new IdentityRole("Admin"),
                    new IdentityRole("User")
                };

                foreach (var role in roles)
                {
                    await _roleManager.CreateAsync(role);
                }
            }

            if (!_userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser
                {
                    UserName = "superadmin",
                    Email = "superadmin@example.com",
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(superAdmin, "Super@123");
                if (result.Succeeded)
                {
                    await _userManager.AddToRolesAsync(superAdmin, new[] { "SuperAdmin", "Admin", "User" });
                }

                var admin = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@example.com",
                    EmailConfirmed = true
                };

                var adminResult = await _userManager.CreateAsync(admin, "Admin@123");
                if (adminResult.Succeeded)
                {
                    await _userManager.AddToRoleAsync(admin, "Admin");
                }
            }
            _context.SaveChanges();

        }
    }
}
