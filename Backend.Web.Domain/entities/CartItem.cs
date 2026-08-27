namespace Backend.Web.Domain.Entities;

public class CartItem{
    public required string ProductId { get; set; }
    public required int Quantity { get; set; }
}
