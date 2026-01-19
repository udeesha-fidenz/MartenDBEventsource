using MartenDB.Aggregates;

namespace MartenDB.Entity
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }

        public static Product Create(ProductCreated created) =>
            new Product
            {
                Name = created.Name,
                Price = created.Price,
                Quantity = created.Quantity
            };

        public void Apply(ProductAdded added) =>
            Quantity += added.Quantity;

        public void Apply(ProductDeleted deleted) =>
            Quantity -= deleted.Quantity;

        public void Apply(ProductDiscounted discounted) =>
            Price -= Price * (discounted.Percentage / 100m);
    }
}
