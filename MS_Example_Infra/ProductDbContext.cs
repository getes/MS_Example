using Microsoft.EntityFrameworkCore;
using MS_Example_Infra.Models;

namespace MS_Example_Infra
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) { }

        public DbSet<dBProduct> Products { get; set; }
    }

}
