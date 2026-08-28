namespace Backend.Web.Application.Dtos.Orders;

public class CreateOrderDto{
    public required int UserId { get; set; }
    public required string Address { get; set; }
    public List<OrderItemDto> OrderItems { get; set; } = [];
    public required string Phone { get; set; }



}
