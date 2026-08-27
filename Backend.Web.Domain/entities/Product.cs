namespace Backend.Web.Domain.Entities;

public class Product{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required decimal Price { get; set; }
    public required int Stock{ get; set; }
}
