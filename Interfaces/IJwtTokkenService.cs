public interface IJwtTokenService
{
    Task<string> GenerateToken(ApplicationUser user);
}
