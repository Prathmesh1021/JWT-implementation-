using JWT_implementation_.Models;
using Microsoft.AspNetCore.Identity.Data;

namespace JWT_implementation_.Interfaces
{
    public interface IAuthService
    {
        User AddUser(User user);
        string Login(LoginRequest loginRequest);
        string Login(RequestModels.LoginRequest loginModel);
    }
}
