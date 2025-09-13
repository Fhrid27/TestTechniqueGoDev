using TestCoptis.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using TestCoptis.Application.Interfaces.Repositories;

namespace TestCoptis.Infrastructure.Configuration
{
    public class AppDbContext : DbContext, IUnitOfWork
    {

        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Formula> Formulas { get; set; }
        public DbSet<RawMaterial> RawMaterials { get; set; }
        public DbSet<Price> Prices { get; set; }
        public DbSet<Substance> Substances { get; set; }
        public DbSet<FormulaRawMaterial> FormulaRawMaterials { get; set; }
        public DbSet<RawMaterialSubstance> RawMaterialSubstances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FormulaRawMaterial>()
                .HasKey(fm => new { fm.FormulaId, fm.RawMaterialId });

            modelBuilder.Entity<FormulaRawMaterial>()
                .HasOne(fm => fm.Formula)
                .WithMany(f => f.FormulaRawMaterials)
                .HasForeignKey(fm => fm.FormulaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FormulaRawMaterial>()
                .HasOne(fm => fm.RawMaterial)
                .WithMany(rm => rm.FormulaRawMaterials)
                .HasForeignKey(fm => fm.RawMaterialId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RawMaterialSubstance>()
                .HasKey(rms => new { rms.RawMaterialId, rms.SubstanceId });

            modelBuilder.Entity<RawMaterialSubstance>()
                .HasOne(rms => rms.RawMaterial)
                .WithMany(rm => rm.RawMaterialSubstances)
                .HasForeignKey(rms => rms.RawMaterialId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RawMaterialSubstance>()
                .HasOne(rms => rms.Substance)
                .WithMany(s => s.RawMaterialSubstances)
                .HasForeignKey(rms => rms.SubstanceId)
                .OnDelete(DeleteBehavior.Cascade);

            foreach (var property in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetColumnType("decimal(18,2)");
            }

            base.OnModelCreating(modelBuilder);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await base.SaveChangesAsync();
        }
    }
}
