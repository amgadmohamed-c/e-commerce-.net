namespace Backend.Web.Application.Dtos.Users;

public class CreateUserDto{
   public required string Name { get; set; }
   public required string Email { get; set; }
   public required string Password { get; set; }
   public string? Address { get; set; }
   public string? Phone { get; set; }
}
