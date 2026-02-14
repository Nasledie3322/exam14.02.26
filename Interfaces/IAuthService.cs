using WebApi.DTOs;
using WebApi.Responce;

namespace WebApi.Interfaces;

public interface IAuthService
{
    Task<Response<string>> Register(RegisterDto dto);
    Task<Response<string>> Login(LoginDto dto);
}
