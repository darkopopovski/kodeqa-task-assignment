using kodeqa_task_assignment.Context;
using kodeqa_task_assignment.Model;
using Microsoft.EntityFrameworkCore;

namespace kodeqa_task_assignment.Repository
{
    public interface IProductRepository
    {
        Task<List<Product>> GetProducts();
        Task<Product> GetProductById(int id);
        Task<Product> CreateProduct(Product product);
        Task<Product> UpdateProduct(Product product);
        Task DeleteProduct(Product product);
    }
}
