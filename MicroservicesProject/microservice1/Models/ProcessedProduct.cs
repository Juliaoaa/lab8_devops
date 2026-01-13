namespace Microservice1.Models
{
    public class ProcessedProduct
    {
        public int Id { get; set; }
        public string OriginalName { get; set; }
        public string ProcessedName { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal ProcessedPrice { get; set; }
        public int OriginalQuantity { get; set; }
        public int ProcessedQuantity { get; set; }
        public string Category { get; set; }
        public DateTime ProcessedAt { get; set; }
    }
}