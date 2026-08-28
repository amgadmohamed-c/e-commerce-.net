namespace Backend.Web.Application.Interfaces;
using Backend.Web.Application.Dtos.Products;
using Backend.Web.Domain.Entities;


public interface IProductService{

    public Product CreateProduct(CreateProductDto product);
    public Product UpdateProduct(UpdateProductDto product);
    public void DeleteProduct(int productId);
    public Product? GetProductById(int productId);

}
