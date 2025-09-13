using TestCoptis.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using TestCoptis.Application.DTOs;

namespace TestCoptis.Application.Interfaces.Services
{
    public interface IFormulaService : IGenericService<Formula>
    {
        Task DeleteFormulaAsync(int id);
        Task ImportFormulaAsync(FormulaDto import);
        Task<List<Formula>> GetAllWithDetailsAsync();
    }
    public interface IRawMaterialService : IGenericService<RawMaterial>
    {
    }

    public interface ISubstanceService : IGenericService<Substance>
    {
        Task<List<SubstanceSummaryDto>> GetSubstanceSummariesAsync();
    }

    public class SubstanceSummaryDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal TotalWeight { get; set; }
        public int FormulaCount { get; set; }
    }

    public interface IPriceService : IGenericService<Price>
    {
    }

    public interface IFormulaRawMaterialService : IGenericService<FormulaRawMaterial>
    {
        Task<FormulaRawMaterial?> GetByIdsAsync(int formulaId, int rawMaterialId);
    }

    public interface IRawMaterialSubstanceService : IGenericService<RawMaterialSubstance>
    {
        Task<RawMaterialSubstance?> GetByIdsAsync(int rawMaterialId, int substanceId);
    }
}
