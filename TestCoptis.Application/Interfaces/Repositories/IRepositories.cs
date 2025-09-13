using TestCoptis.Domain.Entities;

namespace TestCoptis.Application.Interfaces.Repositories
{
    public interface ISubstanceRepository : IGenericRepository<Substance> { }
    public interface IRawMaterialRepository : IGenericRepository<RawMaterial> { }
    public interface IPriceRepository : IGenericRepository<Price> { }
    public interface IFormulaRepository : IGenericRepository<Formula> {
        Task<List<Formula>> GetAllWithDetailsAsync();
    }
    public interface IFormulaRawMaterialRepository : IGenericRepository<FormulaRawMaterial> { }
    public interface IRawMaterialSubstanceRepository : IGenericRepository<RawMaterialSubstance> { }
}
