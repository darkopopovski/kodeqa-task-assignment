using kodeqa_task_assignment.Model.dto;
using kodeqa_task_assignment.Model.request;
using kodeqa_task_assignment.Service;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace kodeqa_task_assignment.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        private readonly IProductService productService;

        public ProductsController(IProductService productService)
        {
            this.productService = productService;
        }

        [HttpGet]
        public async Task<List<ProductDto>> GetProducts()
        {
            return await productService.GetProducts();
        }

        [HttpGet("{id}")]
        public async Task<ProductDto> GetProductById(int id)
        {
            return await productService.GetProductById(id);
        }

        [HttpPost]
        public async Task<ProductDto> CreateProduct([FromBody] ProductRequest request)
        {
            return await productService.CreateProduct(request);
        }

        [HttpPut("{id}")]
        public async Task<ProductDto> UpdateProductById([FromBody] ProductRequest request, int id)
        {
            return await productService.UpdateProductById(request, id);
        }

        [HttpDelete("{id}")]
        public async Task DeleteProductById(int id)
        {
            await productService.DeleteProductById(id);
        }
    }
}
