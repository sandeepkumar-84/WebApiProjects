using ProductsStore.API.Models;

namespace ProductsStore.API.Data
{
    public class ProductRepository : IProductRepository
    {
        private readonly List<Product> listProducts;
        public ProductRepository()
        {
            listProducts = new List<Product>();

            listProducts.Add(new Product { Id = 1, Name = "Phone" });
            listProducts.Add(new Product { Id = 2, Name = "Headphones" });
            listProducts.Add(new Product { Id = 3, Name = "Laptop" });

        }
        public ICollection<Product> GetProducts()
        {
            return listProducts;
        }

        public Product GetProduct(int Id)
        {
            return listProducts.FirstOrDefault(p => p.Id.Equals(Id));
        }
        public int AddProduct(ProductDto ProductDto)
        {
            var p = new Product();
            p.Id = listProducts.Max(x => x.Id) + 1;
            p.Name = ProductDto.Name;
            listProducts.Add(p);

            return p.Id;
        }

        public void DeleteProduct(int Id)
        {
            var p = listProducts.FirstOrDefault(p => p.Id == Id);
            if (p == null) return;            
            
            listProducts.Remove(p);            
        }

        public void PutProduct(Product p)
        {
            var updProd = listProducts.FirstOrDefault(l=> l.Id == p.Id);

            if (updProd == null) return ;

            updProd.Name = p.Name;
        }
    }
}
