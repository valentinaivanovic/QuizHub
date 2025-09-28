using KvizWebServer.DTO.User.Request;
using System.Collections.Generic;

namespace KvizWebServer.Interfaces
{
    public interface IUserService
    {
        string Login(LoginRequestDTO loginDto);

        List<string> GetUsers();

        string Registration(RegistrationRequestDTO registrationDto);

        string GetProfileImage(string username);
    }
}
