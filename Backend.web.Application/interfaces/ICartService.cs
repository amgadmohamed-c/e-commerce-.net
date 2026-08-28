namespace Backend.Web.Application.Interfaces;
using Backend.Web.Domain.Entities;
using Backend.Web.Application.Dtos.Cart;
public interface ICartService {
    public Cart CreateCart(AddtoCartDto cart);
    public Cart UpdateCart(UpdateCartItemDto cart);
    public void DeleteCart(int cartId);
    public Cart? GetCartById(int cartId);
}
