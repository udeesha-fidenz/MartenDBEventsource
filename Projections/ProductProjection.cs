using MartenDB.Aggregates;
using MartenDB.Entity;

namespace MartenDB.Projections
{
    public class ProductProjection
    {
        public static Product Create(ProductCreated created) =>
            new Product
            {
                Name = created.Name,
                Price = created.Price,
                Quantity = created.Quantity
            };

        public void Apply(ProductAdded added, Product product) =>
            product.Quantity += added.Quantity;

        public void Apply(ProductDeleted deleted, Product product) =>
            product.Quantity -= deleted.Quantity;

        public void Apply(ProductDiscounted discounted, Product product) =>
            product.Price -= product.Price * (discounted.Percentage / 100m);
    }
}
