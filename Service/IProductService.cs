using Azure.Core;
using kodeqa_task_assignment.Model;
using kodeqa_task_assignment.Model.dto;
using kodeqa_task_assignment.Model.request;

namespace kodeqa_task_assignment.Service
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetProducts();
        Task<ProductDto> GetProductById(int id);
        Task<ProductDto> CreateProduct(ProductRequest request);
        Task<ProductDto> UpdateProductById(ProductRequest request, int id);
        Task DeleteProductById(int id);
    }
}
