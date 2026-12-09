using InkSpace.Api.Data;
using InkSpace.Api.DTOs;
using InkSpace.Api.Models;
using InkSpace.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InkSpace.Api.Services;

public class AuthService
{
    private readonly AppDbContext _dbContext;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(AppDbContext dbContext, ITokenService tokenService, IPasswordHasher<User> passwordHasher)
    {
        _dbContext = dbContext;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }


    public async Task<LoginResult> LoginAsync(string email, string password)
    {
        var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        var matchPassword = _passwordHasher.VerifyHashedPassword(user, user.HashPassword, password);

        if (matchPassword == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Invalid email or password");
        }

        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();
        var hashedRefreshToken = _tokenService.HashToken(refreshToken);

        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            HashToken = hashedRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
        });

        await _dbContext.SaveChangesAsync();


        return new LoginResult { AccessToken = accessToken, RefreshToken = refreshToken };
    }


    public async Task<LoginResult> RefreshTokenAsync(string refreshToken)
    {
        var hashedRefreshToken = _tokenService.HashToken(refreshToken);
        var existingRefreshToken = await _dbContext.RefreshTokens.Include(rt => rt.User)
            .SingleOrDefaultAsync(rt => rt.HashToken == hashedRefreshToken);

        if (existingRefreshToken == null || existingRefreshToken.ExpiresAt <= DateTime.UtcNow || existingRefreshToken.RevokedAt != null)
        {
            throw new UnauthorizedAccessException("Invalid refresh token");
        }

        existingRefreshToken.RevokedAt = DateTime.UtcNow;

        var accessToken = _tokenService.GenerateAccessToken(existingRefreshToken.User);
        var newRefreshToken = _tokenService.GenerateRefreshToken();


        var hashedNewRefreshToken = _tokenService.HashToken(newRefreshToken);

        _dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserId = existingRefreshToken.UserId,
            HashToken = hashedNewRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),

        });

        await _dbContext.SaveChangesAsync();

        return new LoginResult { AccessToken = accessToken, RefreshToken = newRefreshToken };

    }


    public async Task LogoutAsync(string refreshToken)
    {
        var hashedRefreshToken = _tokenService.HashToken(refreshToken);

        var existingRefreshToken = await _dbContext.RefreshTokens
            .SingleOrDefaultAsync(rt => rt.HashToken == hashedRefreshToken);

        if (existingRefreshToken != null)
        {
            existingRefreshToken.RevokedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();
        }
    }


}
