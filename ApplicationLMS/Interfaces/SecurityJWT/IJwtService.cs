using DomainLMS.Models;

namespace ApplicationLMS.Interfaces.SecurityJWT
{
    public interface IJwtService
    {
        string GenerateToken(Users user);
    }
}
