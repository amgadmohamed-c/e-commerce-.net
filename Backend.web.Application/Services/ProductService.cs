namespace Backend.Web.Application.Services;
using Backend.Web.Application.Interfaces;
using Backend.Web.Domain.Interfaces;
using Backend.Web.Domain.Entities;
using Backend.Web.Application.Dtos.Products;
public class ProductService : IProductService{
    private readonly IProductRepository _productRepository;
    public ProductService(IProductRepository productRepository){
        _productRepository = productRepository;
    }
    public Product CreateProduct(CreateProductDto product){
        Product newproduct = new Product{
            Name = product.Name,
            Description = product.Description??"",
            Price = product.Price,
            Stock = product.Stock
        };
        return _productRepository.CreateProduct(newproduct);
    }

    public Product UpdateProduct(UpdateProductDto product){
        Product? productById = _productRepository.GetProductById(product.ProductId);
        if(productById == null){
            throw new Exception("Product not found");
        }
        productById.Name = product.Name??productById.Name;
        productById.Description = product.Description??productById.Description;
        productById.Price = product.Price??productById.Price;
        productById.Stock = product.Stock??productById.Stock;

        return _productRepository.UpdateProduct(productById);
    }
    public void DeleteProduct(int productId){

        _productRepository.DeleteProduct(productId);
    }
    public Product? GetProductById(int productId){
        return _productRepository.GetProductById(productId);
    }
}
