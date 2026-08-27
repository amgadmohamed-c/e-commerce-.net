namespace Backend.Web.Domain.Interfaces;
using Backend.Web.Domain.Entities;
public interface ICart{
    public Cart CreateCart(Cart cart);
    public Cart UpdateCart(Cart cart);
    public void DeleteCart(int cartId);
    public Cart? GetCartById(int cartId);
}
