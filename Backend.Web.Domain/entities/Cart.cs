namespace Backend.Web.Domain.Entities;

public class Cart{
    public int Id { get; set; }
    public int UserId { get; set; }
    public CreateUserDto User { get; set; }= null! ;
    public List<CartItem>Items{ get; set; }= [];
}
