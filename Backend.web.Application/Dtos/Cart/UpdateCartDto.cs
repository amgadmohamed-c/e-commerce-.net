namespace Backend.Web.Application.Dtos.Cart;

public class UpdateCartItemDto{
    public required int CartId { get; set; }
    public required int ProductId { get; set; }
    public required int Quantity { get; set; }
}
