using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ResturantApp.Models;
using RestaurantOrderingSystem.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RestaurantOrderingSystem.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Auto-migrate database
            await context.Database.MigrateAsync();

            // Seed Roles
            string[] roleNames = { "Admin", "Manager", "Kitchen", "Waiter", "Customer" };
            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Seed Admin User
            var adminEmail = "admin@restaurant.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Restaurant Admin",
                    EmailConfirmed = true
                };
                var createPowerUser = await userManager.CreateAsync(adminUser, "AdminPassword123!");
                if (createPowerUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
            else
            {
                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Seed Manager User
            var managerEmail = "manager@restaurant.com";
            var managerUser = await userManager.FindByEmailAsync(managerEmail);
            if (managerUser == null)
            {
                managerUser = new ApplicationUser
                {
                    UserName = managerEmail,
                    Email = managerEmail,
                    FullName = "Restaurant Manager",
                    EmailConfirmed = true
                };
                var createManager = await userManager.CreateAsync(managerUser, "ManagerPassword123!");
                if (createManager.Succeeded)
                {
                    await userManager.AddToRoleAsync(managerUser, "Manager");
                }
            }

            // Seed Kitchen User
            var kitchenEmail = "kitchen@restaurant.com";
            var kitchenUser = await userManager.FindByEmailAsync(kitchenEmail);
            if (kitchenUser == null)
            {
                kitchenUser = new ApplicationUser
                {
                    UserName = kitchenEmail,
                    Email = kitchenEmail,
                    FullName = "Restaurant Kitchen Staff",
                    EmailConfirmed = true
                };
                var createKitchen = await userManager.CreateAsync(kitchenUser, "KitchenPassword123!");
                if (createKitchen.Succeeded)
                {
                    await userManager.AddToRoleAsync(kitchenUser, "Kitchen");
                }
            }

            // Seed Waiter User
            var waiterEmail = "waiter@restaurant.com";
            var waiterUser = await userManager.FindByEmailAsync(waiterEmail);
            if (waiterUser == null)
            {
                waiterUser = new ApplicationUser
                {
                    UserName = waiterEmail,
                    Email = waiterEmail,
                    FullName = "Restaurant Waiter Staff",
                    EmailConfirmed = true
                };
                var createWaiter = await userManager.CreateAsync(waiterUser, "WaiterPassword123!");
                if (createWaiter.Succeeded)
                {
                    await userManager.AddToRoleAsync(waiterUser, "Waiter");
                }
            }

            // Seed Tables
            if (!context.Tables.Any())
            {
                for (int i = 1; i <= 10; i++)
                {
                    context.Tables.Add(new Table
                    {
                        TableNumber = $"Table {i}",
                        QrCodeUrl = $"/scan/{i}"
                    });
                }
                await context.SaveChangesAsync();
            }
        }
    }
}
