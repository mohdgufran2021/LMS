using DomainLMS.Models;

namespace ApplicationLMS.Interfaces.User
{
    public interface IUserRepository
    {
        Task<Response> CreateUserAsync(Users user);
        Task<Response> LoginUser(string userName, string password);
    }
}
