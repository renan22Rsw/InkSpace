namespace InkSpace.Api.Models;

public class User
{

    public Guid Id { get; set; }

    public required string Name { get; set; }

    public required string Email { get; set; }

    public required string HashPassword { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();



}
