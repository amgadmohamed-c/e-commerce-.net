namespace Backend.Web.Domain.Entities;

public class Order{
    public required string UserId { get; set; }
    public required Cart Cart { get; set; }
    public required decimal Total { get; set; }
}
