using ApplicationLMS.DTOs;

namespace ApplicationLMS.Interfaces.User
{
    public interface IUserService
    {
        Task<Response> CreateUserAsync(CreateUserRequest request);
        Task<Response> LoginUser(string userName, string password);
    }
}
