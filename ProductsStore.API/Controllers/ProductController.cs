using Microsoft.AspNetCore.Mvc;
using ProductsStore.API.Data;
using ProductsStore.API.Models;

namespace ProductsStore.API.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController(IProductRepository productRepository) : ControllerBase
    {
        private readonly IProductRepository _productRepository = productRepository;

        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetProducts()
        {
            return Ok(_productRepository.GetProducts());
        }

        [HttpGet("{Id}",Name = "GetProduct")]
        public ActionResult<Product> GetProduct(int Id)
        {
            var p = _productRepository.GetProduct(Id);
            if (p == null) return NotFound();

            return p;
        }
        [HttpPost]
        public ActionResult<Product> CreateProduct([FromBody] ProductDto NewProduct)
        {
            int id = _productRepository.AddProduct(NewProduct);
            var p = _productRepository.GetProduct(id);

            return CreatedAtRoute("GetProduct", new { id }, p);
        }

        [HttpDelete("{Id}")]
        public ActionResult DeleteProduct(int Id)
        {
            var p = _productRepository.GetProduct(Id);
            if (p == null) return NotFound();

            _productRepository.DeleteProduct(Id);
            return NoContent();
        }

        [HttpPut("{Id}")]
        public ActionResult PutProduct(int Id, Product p)
        {
            if (Id != p.Id) return BadRequest("Id doesnt match the body");

            var updProd = _productRepository.GetProduct(p.Id);

            if (updProd == null) return NotFound();

            _productRepository.PutProduct(p);

            return NoContent();
        }
    }
}
