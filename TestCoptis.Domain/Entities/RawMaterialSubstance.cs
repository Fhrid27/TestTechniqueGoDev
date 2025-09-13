namespace TestCoptis.Domain.Entities
{
    public class RawMaterialSubstance
    {
        public int RawMaterialId { get; set; }
        public RawMaterial RawMaterial { get; set; } = null!;
        public int SubstanceId { get; set; }
        public Substance Substance { get; set; } = null!;
        public decimal Percentage { get; set; }
    }
}
