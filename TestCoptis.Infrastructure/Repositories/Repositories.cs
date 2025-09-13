using Microsoft.EntityFrameworkCore;
using TestCoptis.Application.Interfaces.Repositories;
using TestCoptis.Domain.Entities;
using TestCoptis.Infrastructure.Configuration;

namespace TestCoptis.Infrastructure.Repositories
{
    public class SubstanceRepository : GenericRepository<Substance>, ISubstanceRepository
    {
        public SubstanceRepository(AppDbContext context) : base(context) { }
    }

    public class RawMaterialRepository : GenericRepository<RawMaterial>, IRawMaterialRepository
    {
        public RawMaterialRepository(AppDbContext context) : base(context) { }
    }

    public class PriceRepository : GenericRepository<Price>, IPriceRepository
    {
        public PriceRepository(AppDbContext context) : base(context) { }
    }

    public class FormulaRepository : GenericRepository<Formula>, IFormulaRepository
    {
        private readonly AppDbContext _context;

        public FormulaRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Formula>> GetAllWithDetailsAsync()
        {
            var formulasWithDetails = await _context.Formulas
                .Include(f => f.FormulaRawMaterials)
                    .ThenInclude(frm => frm.RawMaterial)
                        .ThenInclude(rm => rm.RawMaterialSubstances)
                            .ThenInclude(rms => rms.Substance)
                .Include(f => f.FormulaRawMaterials)
                    .ThenInclude(frm => frm.RawMaterial)
                        .ThenInclude(rm => rm.Price)
                .ToListAsync();
            return formulasWithDetails;
        }
    }

    public class FormulaRawMaterialRepository : GenericRepository<FormulaRawMaterial>, IFormulaRawMaterialRepository
    {
        public FormulaRawMaterialRepository(AppDbContext context) : base(context) { }
    }

    public class RawMaterialSubstanceRepository : GenericRepository<RawMaterialSubstance>, IRawMaterialSubstanceRepository
    {
        public RawMaterialSubstanceRepository(AppDbContext context) : base(context) { }
    }
}