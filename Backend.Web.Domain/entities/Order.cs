namespace Backend.Web.Domain.Entities;


public class Order{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }= null! ;
    public List<OrderItem>Items{ get; set; }= [];
    public double TotalPrice { get; set; }

}
