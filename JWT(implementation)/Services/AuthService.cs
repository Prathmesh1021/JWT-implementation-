using JWT_implementation_.Context;
using JWT_implementation_.Interfaces;
using JWT_implementation_.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace JWT_implementation_.Services
{
    public class AuthService : IAuthService
    {
        private readonly JwtContext _jwtService;
        private readonly IConfiguration _configuration;
        public AuthService(JwtContext jwtContext, IConfiguration configuration)
        {
            _jwtService = jwtContext;
            _configuration = configuration;

        }
        public User AddUser(User user)
        {
            var addedUser = _jwtService.Users.Add(user);
            _jwtService.SaveChanges();
            return addedUser.Entity;

        }

        public string Login(LoginRequest loginRequest)
        {
            if (loginRequest.Email != null && loginRequest.Email != null)
            {
                var user = _jwtService.Users.SingleOrDefault(s => s.Email == loginRequest.Email && s.Password == loginRequest.Password);
                if (user != null)
                {
                    var claims = new[]
                    {
                        new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
                        new Claim("Id", user.Id.ToString()),
                        new Claim("UserName", user.Name),
                        new Claim("Email", user.Email)
                    };

                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                    var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                    var token = new JwtSecurityToken(
                        _configuration["Jwt:Issuer"],
                        _configuration["Jwt:Audience"],
                        claims,
                        expires: DateTime.UtcNow.AddMinutes(10),
                        signingCredentials: signIn);

                    var jwtToken = (new JwtSecurityTokenHandler().WriteToken(token));
                    return jwtToken;
                }
                else
                {
                    throw new Exception("User are not valid");
                }
            }
            else
            {
                throw new Exception("credintial are not valid");
            }
        }

        User IAuthService.AddUser(User user)
        {
            throw new NotImplementedException();
        }

        string IAuthService.Login(LoginRequest loginRequest)
        {
            throw new NotImplementedException();
        }

        string IAuthService.Login(RequestModels.LoginRequest loginModel)
        {
            throw new NotImplementedException();
        }
    }
    }













