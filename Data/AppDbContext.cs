using Microsoft.EntityFrameworkCore;
using manufacture_practice.Model.Entities;
using manufacture_practice.Model.Enums;

namespace manufacture_practice.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers {get;set;}
        public DbSet<Wip> Wips {get;set;}
        public DbSet<RawMaterial> RawMaterials {get;set;}
        public DbSet<WipRawMaterial> WipRawMaterials {get;set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Wip>()
                .Property(w => w.Operation)
                .HasConversion<string>();

            modelBuilder.Entity<Wip>()
                .Property(w => w.Status)
                .HasConversion<string>();

            modelBuilder.Entity<RawMaterial>()
                .Property(w => w.UnitOfMeasure)
                .HasConversion<string>();
        }
    }
}

