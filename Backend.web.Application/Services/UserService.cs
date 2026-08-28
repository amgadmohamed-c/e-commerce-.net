namespace Backend.Web.Application.Services;
using Backend.Web.Application.Interfaces;
using Backend.Web.Domain.Interfaces;
using Backend.Web.Domain.Entities;
using Backend.Web.Application.Dtos.Users;
public class UserService : IUserService{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    public UserService(IUserRepository userRepository , IPasswordHasher passwordHasher){
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }
    public User CreateUser(CreateUserDto user){

        User newUser = new User{
            Name = user.Name,
            PasswordHash=_passwordHasher.HashPassword(user.Password),
            Email = user.Email,
            Phone = user.Phone,
            Address = user.Address
        };

        return _userRepository.CreateUser(newUser);
    }

    public User UpdateUser(UpdateUserDto user){


        User? userById = _userRepository.GetUserById(user.Id);
        if(userById == null){
            throw new Exception("User not found");
        }

        userById.Name = user.Name??userById.Name;
        userById.Email = user.Email??userById.Email;
        userById.Phone = user.Phone??userById.Phone;
        userById.Address = user.Address??userById.Address;

        return _userRepository.UpdateUser(userById);

    }
    public void DeleteUser(int userId){
        _userRepository.DeleteUser(userId);
    }
    public User? GetUserById(int userId){
        return _userRepository.GetUserById(userId);
    }
}
