using ProductsStore.API.Models;
namespace ProductsStore.API.Data
{
    public interface IProductRepository
    {
        public ICollection<Product> GetProducts();
        public Product GetProduct(int Id);

        public int AddProduct(ProductDto ProductDto);
        public void DeleteProduct(int Id);

        public void PutProduct(Product p);
    }
}
