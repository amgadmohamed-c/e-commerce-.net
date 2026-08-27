namespace Backend.Web.Domain.Entities;

public class Cart{
    public required string UserId { get; set; }
    public required List<CartItem> Items { get; set; }
}
