using InkSpace.Api.DTOs;
using InkSpace.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InkSpace.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }


    [HttpPost("sign-in")]

    public async Task<IActionResult> LoginAsync(LoginRequestDto dto)
    {
        var result = await _authService.LoginAsync(dto.Email, dto.Password);
        var response = new LoginResponseDto { AccessToken = result.AccessToken };

        var cookiesOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddDays(7),
            Path = "/api/auth/refresh-token"
        };

        Response.Cookies.Append("refresh_token", result.RefreshToken, cookiesOptions);


        return Ok(response);


    }

    [HttpPost("refresh-token")]

    public async Task<IActionResult> RefreshTokenAsync()
    {
        var token = Request.Cookies["refresh_token"];

        if (string.IsNullOrEmpty(token))
        {
            return Unauthorized(new { message = "Refresh token is missing" });
        }

        var result = await _authService.RefreshTokenAsync(token);

        var response = new LoginResponseDto { AccessToken = result.AccessToken };

        var cookiesOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddDays(7),
            Path = "/api/auth/refresh-token"
        };


        Response.Cookies.Append("refresh_token", result.RefreshToken, cookiesOptions);


        return Ok(response);

    }


    [HttpPost("logout")]

    public async Task<IActionResult> LogoutAsync()
    {
        var token = Request.Cookies["refresh_token"];

        if (!string.IsNullOrEmpty(token))
        {
            await _authService.LogoutAsync(token);
        }

        var cookiesOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/api/auth"
        };

        Response.Cookies.Delete("refresh_token", cookiesOptions);

        return NoContent();
    }

};
