namespace Backend.Web.Application.Interfaces;
using Backend.Web.Application.Dtos.Orders;
using Backend.Web.Domain.Entities;
public interface IOrderService{
    public Order CreateOrder(CreateOrderDto order);
    public Order UpdateOrder(UpdateOrderDto order);
    public void DeleteOrder(int orderId);
    public Order? GetOrderById(int orderId);
}
