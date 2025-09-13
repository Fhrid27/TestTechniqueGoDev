using System.ComponentModel.DataAnnotations;

namespace TestCoptis.Domain.Entities
{
    public class RawMaterial
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public Price Price { get; set; } = new();
        public ICollection<RawMaterialSubstance> RawMaterialSubstances { get; set; } = new List<RawMaterialSubstance>();
        public ICollection<FormulaRawMaterial> FormulaRawMaterials { get; set; } = new List<FormulaRawMaterial>();
    }
}
