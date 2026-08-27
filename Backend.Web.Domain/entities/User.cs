
namespace Backend.Web.Domain.Entities;
using Backend.Web.Domain.Enums;
public class User{
    public int Id { get; set; }
    public required  string Name { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public Cart? Cart { get; set; }
    public List<Order>Orders { get; set; } = [] ;
    public UserRole Role { get; set; }

}
