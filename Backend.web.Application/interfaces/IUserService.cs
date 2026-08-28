namespace Backend.Web.Application.Interfaces;
using Backend.Web.Domain.Entities;
using Backend.Web.Application.Dtos.Users;
public interface IUserService{
    public User CreateUser(CreateUserDto user);
    public User UpdateUser(UpdateUserDto user);
    public void DeleteUser(int userId);
    public User? GetUserById(int userId);
}
