using InkSpace.Api.Models;

namespace InkSpace.Api.Services.Interfaces;

public interface ITokenService
{

    string GenerateAccessToken(User user);

    string GenerateRefreshToken();

    string HashToken(string token);

}
