using ApplicationLMS.DTOs;
using ApplicationLMS.Interfaces.SecurityJWT;
using ApplicationLMS.Interfaces.User;
using BCrypt.Net;
using DomainLMS.Models;

namespace ApplicationLMS.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        public UserService(IUserRepository userRepository, IJwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }


        public async Task<Response> CreateUserAsync(CreateUserRequest request)
        {
            var user = new Users
            {
                Name = request.Name,
                Surname = request.Surname,
                Login = request.Login,
                Email = request.Email,
                Timezone = request.Timezone,
                Locale = request.Locale,
                EmailNotifications = true,
                UserTypeId = request.UserTypeId,
                Status = true,
                //PasswordHash = request.Password,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Description = request.Description,
                CreatedDate = DateTime.Now
            };
            var newUserId = await _userRepository.CreateUserAsync(user);
            return new Response
            {
                Success = true,
                Message = "User created successfully",
                Data = newUserId
            };
        }


        public async Task<Response> LoginUser(string userName, string password)
        {
            var loginUser = await _userRepository.LoginUser(userName, password);
            if(loginUser.Success)
            {
                var mapLoginUser = (Users)loginUser.Data!;
                var token = _jwtService.GenerateToken(mapLoginUser);
                return new Response
                {
                    Success = true,
                    Message = "User created successfully",
                    Data = token
                };
            }
            return new Response
            {
                Success = false,
                Message = "Login Failed!"
            };
        }
    }
}
