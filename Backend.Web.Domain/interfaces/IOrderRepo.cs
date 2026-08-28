namespace Backend.Web.Domain.Interfaces;
using Backend.Web.Domain.Entities;
public interface IOrderRepository{
    public Order CreateOrder(Order order);
    public Order UpdateOrder(Order order);
    public void DeleteOrder(int orderId);
    public Order? GetOrderById(int orderId);
}
