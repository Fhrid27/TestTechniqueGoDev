using System.ComponentModel.DataAnnotations;

namespace TestCoptis.Domain.Entities
{
    public class Formula
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public decimal Weight { get; set; }
        public string WeightUnit { get; set; }
        public ICollection<FormulaRawMaterial> FormulaRawMaterials { get; set; } = new List<FormulaRawMaterial>();

        public decimal GetTotalCost()
        {
            if (FormulaRawMaterials == null || !FormulaRawMaterials.Any())
                return 0;
            decimal total = 0;
            foreach (var frm in FormulaRawMaterials)
            {
                var price = frm.RawMaterial?.Price?.Amount ?? 0;
                total += (decimal)(price * frm.Percentage / 100);
            }
            return Math.Round(total, 2, MidpointRounding.AwayFromZero);
        }
    }
}
