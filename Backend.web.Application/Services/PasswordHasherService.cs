namespace Backend.Web.Application.Services;
using Backend.Web.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using Backend.Web.Domain.Entities;

public class PasswordHasherService : IPasswordHasher{
    public string HashPassword(string password ){
        var hasher = new PasswordHasher<User>();
        string hashedPassword = hasher.HashPassword(null!,password);
        return hashedPassword;

    }
    public bool VerifyPassword(string password, string passwordHash){
        var hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(null!,passwordHash,password);
        if(result == PasswordVerificationResult.Failed){
            return false;
        }
        return  true;

    }
}
