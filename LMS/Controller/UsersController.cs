using ApplicationLMS.DTOs;
using ApplicationLMS.Interfaces.User;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace PresentationLMS.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpPost("create")]
        public async Task<IActionResult> CreateUsers([FromBody] CreateUserRequest user)
        {
            var result = await _userService.CreateUserAsync(user);
            return Ok(result);
        }


        [HttpPost("login")]
        public async Task<IActionResult> LoginUser([FromBody] LoginRequest login)
        {
            var result = await _userService.LoginUser(login.UserName, login.Password);
            return Ok(result);
        }
    }
}
