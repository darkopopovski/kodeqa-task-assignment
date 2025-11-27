using kodeqa_task_assignment.Context;
using kodeqa_task_assignment.Model;
using Microsoft.EntityFrameworkCore;

namespace kodeqa_task_assignment.Repository.impl
{
    public class ProductRepositoryImpl : IProductRepository
    {

        private readonly ApplicationDbContext applicationDbContext;

        public ProductRepositoryImpl(ApplicationDbContext applicationDbContext)
        {
            this.applicationDbContext = applicationDbContext;
        }

        public async Task<List<Product>> GetProducts()
        {
            return await applicationDbContext.Products.ToListAsync();
        }

        public async Task<Product> GetProductById(int id)
        {
            var product = await applicationDbContext.Products.FindAsync(id);

            if (product == null)
                throw new KeyNotFoundException();

            return product;
        }

        public async Task<Product> CreateProduct(Product product)
        {
            await applicationDbContext.Products.AddAsync(product);
            await applicationDbContext.SaveChangesAsync();

            return product;
        }

        public async Task<Product> UpdateProduct(Product product)
        {
            applicationDbContext.Products.Update(product);
            await applicationDbContext.SaveChangesAsync();

            return product;
        }

        public async Task DeleteProduct(Product product)
        { 
            applicationDbContext.Products.Remove(product);
            await applicationDbContext.SaveChangesAsync();
        }
    }
}
