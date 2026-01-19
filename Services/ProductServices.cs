using Marten;
using MartenDB.Aggregates;
using MartenDB.Entity;

namespace MartenDB.Services
{
    public class ProductService
    {
        private readonly IDocumentStore _store;

        public ProductService(IDocumentStore store)
        {
            _store = store;
        }

        public async Task<Guid> CreateProductAsync(ProductCreated created)
        {
            var id = Guid.NewGuid();
            await using var session = _store.LightweightSession();
            session.Events.StartStream(id, created);
            await session.SaveChangesAsync();
            return id;
        }

        public async Task AddProductAsync(Guid productId, ProductAdded added)
        {
            await using var session = _store.LightweightSession();
            session.Events.Append(productId, added);
            await session.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(Guid productId, ProductDeleted deleted)
        {
            await using var session = _store.LightweightSession();
            session.Events.Append(productId, deleted);
            await session.SaveChangesAsync();
        }

        public async Task DiscountProductAsync(Guid productId, ProductDiscounted discounted)
        {
            await using var session = _store.LightweightSession();
            session.Events.Append(productId, discounted);
            await session.SaveChangesAsync();
        }

        public async Task<Product?> GetProductAsync(Guid productId)
        {
            await using var session = _store.QuerySession();
            return await session.LoadAsync<Product>(productId);
        }
    }
}
