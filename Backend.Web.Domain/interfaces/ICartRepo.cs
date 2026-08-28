namespace Backend.Web.Domain.Interfaces;
using Backend.Web.Domain.Entities;
public interface ICartRepository{
    public Cart CreateCart(Cart cart);
    public Cart UpdateCart(Cart cart);
    public void DeleteCart(int cartId);
    public Cart? GetCartByUserId(int UserId);
}
