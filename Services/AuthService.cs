using System.Net;
using Microsoft.AspNetCore.Identity;
using WebApi.DTOs;
using WebApi.Entities;
using WebApi.Interfaces;
using WebApi.Responce;

namespace WebApi.Services;

public class AuthService( UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IJwtTokenService jwtTokenService) : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly RoleManager<IdentityRole> _roleManager = roleManager;
    private readonly IJwtTokenService _jwtTokenService = jwtTokenService;

    public async Task<Response<string>> Register(RegisterDto dto)
    {
        try
        {
            var user = new ApplicationUser
            {
                Email = dto.Email,
                UserName = dto.Email,
                FullName = dto.FullName
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return new Response<string>(HttpStatusCode.BadRequest, "Registration failed");

            var defaultRole = "User";

            if (!await _roleManager.RoleExistsAsync(defaultRole))
                await _roleManager.CreateAsync(new IdentityRole(defaultRole));

            await _userManager.AddToRoleAsync(user, defaultRole);

            return new Response<string>(HttpStatusCode.OK, "Registered successfully");
        }
        catch (Exception ex)
        {
            return new Response<string>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }

    public async Task<Response<string>> Login(LoginDto dto)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
                return new Response<string>(HttpStatusCode.NotFound, "User not found");

            var validPassword = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!validPassword)
                return new Response<string>(HttpStatusCode.BadRequest, "Invalid password");

            var token = await _jwtTokenService.CreateTokenAsync(user);

            return new Response<string>(HttpStatusCode.OK, "Login successful", token);
        }
        catch (Exception ex)
        {
            return new Response<string>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }
}
