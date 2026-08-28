namespace Backend.Web.Application.Services;
using Backend.Web.Application.Interfaces;
using Backend.Web.Domain.Interfaces;
using Backend.Web.Domain.Entities;
using Backend.Web.Application.Dtos.Cart;


public class CartService : ICartService{
    private readonly ICartRepository _cartRepository;
    public CartService(ICartRepository cartRepository){
        _cartRepository = cartRepository;
    }
    public Cart AddToCart(AddtoCartDto cartData){

        Cart? cartByUserId = _cartRepository.GetCartByUserId(cartData.UserId);


        if(cartByUserId != null){
            CartItem? cartItemByProductId = cartByUserId.Items.Find(x => x.ProductId == cartData.ProductId);
            if(cartItemByProductId != null){
                cartItemByProductId.Quantity += cartData.Quantity;
            }
            else{
                CartItem newcartitemobj = new CartItem{
                    ProductId = cartData.ProductId,
                    Quantity = cartData.Quantity
                };
                cartByUserId.Items.Add(newcartitemobj);
            }
            return _cartRepository.UpdateCart(cartByUserId);
        }
        else{


        Cart newcart = new Cart{
            UserId = cartData.UserId,
        };
        CartItem newcartitem = new CartItem{
            ProductId = cartData.ProductId,
            Quantity = cartData.Quantity
        };
        newcart.Items.Add(newcartitem ) ;
        return _cartRepository.CreateCart(newcart);
        }
    }

    public Cart? GetCartByUserId(int UserId){
        return _cartRepository.GetCartByUserId(UserId);

    }
    public void RemoveFromCart(int UserId ,int CartItemId ){
        Cart? cartByUserId = _cartRepository.GetCartByUserId(UserId);
        if(cartByUserId != null){
            CartItem? cartItemById = cartByUserId.Items.Find(x => x.Id == CartItemId);
            if(cartItemById != null){
                cartByUserId.Items.Remove(cartItemById);
                _cartRepository.UpdateCart(cartByUserId);
            }
        }

    }
    public void ClearCart(int UserId){

            var cartByUserId = _cartRepository.GetCartByUserId(UserId);
            if(cartByUserId != null){
                cartByUserId.Items.Clear();
                _cartRepository.UpdateCart(cartByUserId);
            }

    }





}

