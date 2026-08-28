namespace Backend.Web.Application.Interfaces;
using Backend.Web.Domain.Entities;
using Backend.Web.Application.Dtos.Users;
public interface IUserService{
    public CreateUserDto CreateUser(CreateUserDto user);
    public CreateUserDto UpdateUser(UpdateUserDto user);
    public void DeleteUser(int userId);
    public CreateUserDto? GetUserById(int userId);
}
