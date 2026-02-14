using System.Net;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Interfaces;
using WebApi.Responce;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    private readonly IAuthService _authService = authService;

    [HttpPost("register")]
    public async Task<ActionResult<Response<string>>> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new Response<string>(HttpStatusCode.BadRequest, "Invalid input"));

        var result = await _authService.Register(dto);
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<Response<string>>> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new Response<string>(HttpStatusCode.BadRequest, "Invalid input"));

        var result = await _authService.Login(dto);
        return StatusCode((int)result.StatusCode, result);
    }
}
