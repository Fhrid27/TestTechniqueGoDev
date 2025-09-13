using System.ComponentModel.DataAnnotations;

namespace TestCoptis.Domain.Entities
{
    public class Substance
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public ICollection<RawMaterialSubstance> RawMaterialSubstances { get; set; } = new List<RawMaterialSubstance>();
    }
}
