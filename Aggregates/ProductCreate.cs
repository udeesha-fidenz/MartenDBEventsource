namespace MartenDB.Aggregates
{
    public class ProductCreated
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }
    }
}
