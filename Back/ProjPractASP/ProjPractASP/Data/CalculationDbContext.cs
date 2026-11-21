using Microsoft.EntityFrameworkCore;
using ProjPractASP.Model.ForecastModule;

namespace ProjPractASP.Data
{
    public class CalculationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Variant> Variants { get; set; }
        public DbSet<CompanyVariant> Company { get; set; }
        public DbSet<ShareValueVariant> ShareCompanyVariants { get; set; }

        public DbSet<Suppiler> Suppilers { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ContractTerms> ContractTerms { get; set; }
        public DbSet<SuppilerDebt> SuppilerDebts { get; set; }
        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<ShipmentShare> ShipmentShares { get; set; }
        public DbSet<ForecastShipment> ForecastShipments { get; set; }

        public CalculationDbContext(DbContextOptions<CalculationDbContext> options) : base(options) { }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);
        //}
    }
}
