using kodeqa_task_assignment.Model;
using kodeqa_task_assignment.Model.dto;
using kodeqa_task_assignment.Model.request;
using kodeqa_task_assignment.Repository;

namespace kodeqa_task_assignment.Service.impl
{
    public class ProductServiceImpl : IProductService
    {
        private readonly IProductRepository productRepository;

        public ProductServiceImpl(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        public async Task<List<ProductDto>> GetProducts()
        {
            var products = await productRepository.GetProducts();

            //mapping model to dto
            return products.Select(product => MapToProductDto(product)).ToList();
        }

        public async Task<ProductDto> GetProductById(int id)
        {
            var product = await productRepository.GetProductById(id);

            return MapToProductDto(product);
        }

        //logic for stock
        private Boolean IsAvailable = false;
        public async Task<ProductDto> CreateProduct(ProductRequest request)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Quantity = request.Quantity
            };

            var createdProduct = await productRepository.CreateProduct(product);

            return MapToProductDto(createdProduct);
        }

        public async Task<ProductDto> UpdateProductById(ProductRequest request, int id)
        {
            var product = await productRepository.GetProductById(id);

            if (product == null)
                throw new KeyNotFoundException();

            product.Name = request.Name;
            product.Description = request.Description;
            product.Quantity = request.Quantity;

            var updatedProduct = await productRepository.UpdateProduct(product);

            return MapToProductDto(updatedProduct);
        }

        public async Task DeleteProductById(int id)
        {
            var product = await productRepository.GetProductById(id);

            if (product == null)
                throw new KeyNotFoundException();

            await productRepository.DeleteProduct(product);
        }

        private static ProductDto MapToProductDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Quantity = product.Quantity
            };
        }
    }
}
