namespace Backend.Web.Domain.Interfaces;
using Backend.Web.Domain.Entities;
public interface IProductRepository{
   public Product CreateProduct(Product product);
   public Product UpdateProduct(Product product);
   public void DeleteProduct(int productId);
   public Product? GetProductById(int productId);
}
