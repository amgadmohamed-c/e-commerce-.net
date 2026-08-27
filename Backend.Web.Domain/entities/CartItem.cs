namespace Backend.Web.Domain.Entities;



public class CartItem{
    public int Id { get; set; }
    public required int ProductId { get; set; }
    public Product Product { get; set; }= null! ;
    public required int Quantity { get; set; }
}
