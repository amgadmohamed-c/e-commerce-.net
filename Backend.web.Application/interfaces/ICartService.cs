namespace Backend.Web.Application.Interfaces;

using Backend.Web.Domain.Entities;
using Backend.Web.Application.Dtos.Cart;
public interface ICartService {
    public Cart AddToCart(AddtoCartDto cartData);
    public void RemoveFromCart(int UserId ,int CartItemId );
    public Cart? GetCartByUserId(int UserId);
    public void ClearCart(int UserId);
}
