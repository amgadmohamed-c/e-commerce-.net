namespace Backend.Web.Application.Dtos.Orders;
public class UpdateOrderDto{
    public required int OrderId{ get; set; }
    public List<OrderItemDto> OrderItems { get; set; } =[];

    public string? Address { get; set; }
    public string? Phone { get; set; }
}
