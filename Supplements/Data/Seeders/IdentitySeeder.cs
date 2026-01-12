//using Microsoft.AspNetCore.Identity;

//namespace Supplements.Data.Seaders
//{
//    public class IdentitySeeder
//    {
//        public static async Task SeedAsync(IServiceProvider services)
//        {
//            var roleManger=services.GetRequiredService<RoleManager<IdentityRole>>();
//            string[] roles = { "User", "Admin" };
//            foreach (var role in roles)
//            {
//                if(!await roleManger.RoleExistsAsync(role))
//                {
//                    await roleManger.CreateAsync(new IdentityRole(role));
//                }
//            }
//        }
//    }
//}
////////////
using Microsoft.AspNetCore.Identity;
using Supplements.Models;

namespace Supplements.Data.Seaders
{
    public class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "User", "Admin" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            
            string adminEmail = "admin@supplements.com";
            string adminPassword = "Admin@123"; 

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true, 
                    FullName = "System Admin",
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);

                if (result.Succeeded)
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
        }
    }
}
