using System.ComponentModel.DataAnnotations;

namespace TestCoptis.Domain.Entities
{
    public class Price
    {
        [Key]
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string ReferenceUnit { get; set; }
    }
}
