namespace Backend.Web.Domain.Interfaces;
using Backend.Web.Domain.Entities;
public interface IUser{
    public User CreateUser(User user);
    public User UpdateUser(User user);
    public void DeleteUser(int userId);
    public User? GetUserById(int userId);
}
