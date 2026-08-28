namespace Backend.Web.Application.Dtos.Cart;

public class AddtoCartDto{
    public required int UserId { get; set; }
    public required int ProductId { get; set; }
    public required int Quantity { get; set; }
}

