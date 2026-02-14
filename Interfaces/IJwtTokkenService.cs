using WebApi.Entities;

namespace WebApi.Interfaces;

public interface IJwtTokenService
{
    Task<string> CreateTokenAsync(ApplicationUser user);
}
