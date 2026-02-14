public interface IAuthService
{
    Task<Response<string>> Register(RegisterDto dto);
    Task<Response<string>> Login(LoginDto dto);
}
