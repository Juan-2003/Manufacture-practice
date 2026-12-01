using Microsoft.EntityFrameworkCore;
using manufacture_practice.Model.Entities;

namespace manufacture_practice.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers {get;set;}
        public DbSet<Wip> Wips {get;set;}
        public DbSet<RawMaterial> RawMaterials {get;set;}
    }
}

