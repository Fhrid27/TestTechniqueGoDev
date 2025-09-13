using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TestCoptis.Application.DTOs;
using TestCoptis.Application.Interfaces.Repositories;
using TestCoptis.Application.Interfaces.Services;
using TestCoptis.Domain.Entities;

namespace TestCoptis.Application.Services
{
    public class FormulaService : GenericService<Formula>, IFormulaService
    {
        private readonly IFormulaRawMaterialService _formulaRawMaterialService;
        private readonly IRawMaterialService _rawMaterialService;
        private readonly ISubstanceService _substanceService;
        private readonly IPriceService _priceService;
        private readonly IRawMaterialSubstanceService _rawMaterialSubstanceService;
        private readonly IFormulaRepository _formulaRepository;
        private readonly IUnitOfWork _unitOfWork;

        public FormulaService(
            IFormulaRawMaterialService formulaRawMaterialService,
            IRawMaterialService rawMaterialService,
            ISubstanceService substanceService,
            IRawMaterialSubstanceService rawMaterialSubstanceService,
            IPriceService priceService,
            IFormulaRepository repository,
            IUnitOfWork unitOfWork

        ) : base(repository, unitOfWork)
        {
            _formulaRawMaterialService = formulaRawMaterialService;
            _rawMaterialService = rawMaterialService;
            _substanceService = substanceService;
            _priceService = priceService;
            _rawMaterialSubstanceService = rawMaterialSubstanceService;
            _formulaRepository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task DeleteFormulaAsync(int id)
        {
            var formula = await GetByIdAsync(id);
            if (formula == null) return;

            foreach (var frm in formula.FormulaRawMaterials.ToList())
            {
                var rawMaterial = frm.RawMaterial;
                await _formulaRawMaterialService.DeleteAsync(frm);

                // check if raw material is used in other formulas
                var usedElsewhere = (await _formulaRawMaterialService
                    .FindAsync(otherFrm => otherFrm.RawMaterialId == rawMaterial.Id && otherFrm.FormulaId != formula.Id))
                    .Any();

                if (!usedElsewhere)
                {
                    // delete price if exists
                    if (rawMaterial.Price != null)
                        await _priceService.DeleteAsync(rawMaterial.Price);

                    // check rawMaterial substances
                    foreach (var rms in rawMaterial.RawMaterialSubstances.ToList())
                    {
                        var substance = rms.Substance;

                        await _rawMaterialSubstanceService.DeleteAsync(rms);

                        // check if substance is used by any other raw material
                        var substanceUsedElsewhere = (await _rawMaterialSubstanceService
                            .FindAsync(otherRms => otherRms.SubstanceId == substance.Id && otherRms.RawMaterialId != rawMaterial.Id))
                            .Any();

                        if (!substanceUsedElsewhere)
                        {
                            await _substanceService.DeleteAsync(substance);
                        }
                    }

                    await _rawMaterialService.DeleteAsync(rawMaterial);
                }
            }

            await DeleteAsync(formula);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ImportFormulaAsync(FormulaDto import)
        {
            var formula = new Formula
            {
                Name = import.Name,
                Weight = import.Weight,
                WeightUnit = import.WeightUnit
            };

            for (int i = 0; i < import.RawMaterials.Count; i++)
            {
                var rmJson = import.RawMaterials[i];

                var rawMaterial = (await _rawMaterialService
                    .FindAsync(r => r.Name == rmJson.Name))
                    .FirstOrDefault();

                if (rawMaterial == null)
                {
                    rawMaterial = new RawMaterial
                    {
                        Name = rmJson.Name,
                        Price = new Price
                        {
                            Amount = rmJson.Price.Amount,
                            Currency = rmJson.Price.Currency,
                            ReferenceUnit = rmJson.Price.ReferenceUnit
                        }
                    };

                    for (int j = 0; j < rmJson.Substances.Count; j++)
                    {
                        var substanceName = rmJson.Substances[j].Name;
                        var substance = (await _substanceService
                            .FindAsync(s => s.Name == substanceName))
                            .FirstOrDefault() ?? new Substance { Name = substanceName };

                        rawMaterial.RawMaterialSubstances.Add(new RawMaterialSubstance
                        {
                            Substance = substance,
                            Percentage = j < rmJson.SubstancePercentages.Count ? rmJson.SubstancePercentages[j] : 0
                        });
                    }

                    await _rawMaterialService.AddAsync(rawMaterial);
                }

                formula.FormulaRawMaterials.Add(new FormulaRawMaterial
                {
                    Formula = formula,
                    RawMaterial = rawMaterial,
                    Percentage = i < import.RawMaterialPercentages.Count ? import.RawMaterialPercentages[i] : 0
                });
            }

            await AddAsync(formula);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task<List<Formula>> GetAllWithDetailsAsync()
        {
            return await _formulaRepository.GetAllWithDetailsAsync();
        }
    }
    public class RawMaterialService : GenericService<RawMaterial>, IRawMaterialService
    {
        public RawMaterialService(IRawMaterialRepository repository, IUnitOfWork unitOfWork) : base(repository, unitOfWork)
        {
        }
    }

    public class SubstanceService : GenericService<Substance>, ISubstanceService
    {
        private readonly IFormulaRepository _formulaRepository;

        public SubstanceService(ISubstanceRepository repository, IFormulaRepository formulaRepository, IUnitOfWork unitOfWork)
            : base(repository, unitOfWork)
        {
            _formulaRepository = formulaRepository;
        }

        public async Task<List<SubstanceSummaryDto>> GetSubstanceSummariesAsync()
        {
            var formulas = await _formulaRepository.GetAllWithDetailsAsync();

            var map = new Dictionary<string, (decimal TotalWeight, HashSet<int> FormulaIds)>();

            foreach (var formula in formulas)
            {
                decimal formulaWeightGrams = ConvertWeightToGrams(formula.Weight, formula.WeightUnit);

                if (formula.FormulaRawMaterials == null) continue;

                foreach (var frm in formula.FormulaRawMaterials)
                {
                    var rm = frm.RawMaterial;
                    if (rm == null) continue;

                    decimal rawMaterialPercentage = frm.Percentage;
                    if (rawMaterialPercentage <= 0) continue;

                    decimal rmWeightGrams = formulaWeightGrams * rawMaterialPercentage / 100m;

                    var rmSubstances = rm.RawMaterialSubstances?.ToList() ?? new List<RawMaterialSubstance>();
                    if (!rmSubstances.Any()) continue;

                    foreach (var rms in rmSubstances)
                    {
                        decimal subPercent = rms.Percentage > 0 ? rms.Percentage : 100m / rmSubstances.Count;
                        decimal subWeightGrams = rmWeightGrams * subPercent / 100m;

                        if (!map.TryGetValue(rms.Substance.Name, out var entry))
                        {
                            entry = (0, new HashSet<int>());
                            map[rms.Substance.Name] = entry;
                        }

                        entry.TotalWeight += subWeightGrams;
                        entry.FormulaIds.Add(formula.Id);

                        map[rms.Substance.Name] = entry;
                    }
                }
            }

            return map.Select(kvp => new SubstanceSummaryDto
            {
                Name = kvp.Key,
                TotalWeight = System.Math.Round(kvp.Value.TotalWeight, 2),
                FormulaCount = kvp.Value.FormulaIds.Count
            }).ToList();
        }
        private static decimal ConvertWeightToGrams(decimal weight, string? unit)
        {
            unit = (unit ?? "").Trim().ToLowerInvariant();
            return unit switch
            {
                var u when u.StartsWith("kg") => weight * 1000m,
                var u when u.StartsWith("g") => weight,
                var u when u.StartsWith("mg") => weight / 1000m,
                _ => weight
            };
        }
    }

    public class PriceService : GenericService<Price>, IPriceService
    {
        public PriceService(IPriceRepository repository, IUnitOfWork unitOfWork) : base(repository, unitOfWork)
        {
        }
    }

    public class FormulaRawMaterialService : GenericService<FormulaRawMaterial>, IFormulaRawMaterialService
    {
        private readonly IFormulaRawMaterialRepository _repository;

        public FormulaRawMaterialService(IFormulaRawMaterialRepository repository, IUnitOfWork unitOfWork) : base(repository, unitOfWork)
        {
            _repository = repository;
        }

        public async Task<FormulaRawMaterial?> GetByIdsAsync(int formulaId, int rawMaterialId)
        {
            var list = await _repository.FindAsync(f => f.FormulaId == formulaId && f.RawMaterialId == rawMaterialId);
            return list.FirstOrDefault();
        }
    }

    public class RawMaterialSubstanceService : GenericService<RawMaterialSubstance>, IRawMaterialSubstanceService
    {
        private readonly IRawMaterialSubstanceRepository _repository;

        public RawMaterialSubstanceService(IRawMaterialSubstanceRepository repository, IUnitOfWork unitOfWork) : base(repository, unitOfWork)
        {
            _repository = repository;
        }

        public async Task<RawMaterialSubstance?> GetByIdsAsync(int rawMaterialId, int substanceId)
        {
            var list = await _repository.FindAsync(r => r.RawMaterialId == rawMaterialId && r.SubstanceId == substanceId);
            return list.FirstOrDefault();
        }
    }
}
