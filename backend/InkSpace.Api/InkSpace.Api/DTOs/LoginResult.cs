namespace InkSpace.Api.DTOs;

public class LoginResult
{
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
}
