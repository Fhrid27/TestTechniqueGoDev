namespace TestCoptis.Domain.Entities
{
    public class FormulaRawMaterial
    {
        public int FormulaId { get; set; }
        public Formula Formula { get; set; } = null!;
        public int RawMaterialId { get; set; }
        public RawMaterial RawMaterial { get; set; } = null!;
        public decimal Percentage { get; set; }
    }
}
