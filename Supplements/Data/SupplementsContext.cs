using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Supplements.Models;

namespace Supplements.Data
{
    public class SupplementsContext
    : IdentityDbContext<ApplicationUser>
    {
        public SupplementsContext(
            DbContextOptions<SupplementsContext> options)
            : base(options)
        {
        }

        public DbSet<Categories> Categories { get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<OrderItems> OrderItems { get; set; }
        public DbSet<Reviews> Reviews { get; set; }
        public DbSet<Addresses> addresses { get; set; }
    }

}
