using System.ComponentModel.DataAnnotations;

namespace InkSpace.Api.DTOs;

public class UpdateUserDto
{
    [MaxLength(100)]
    public string? Name { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [MinLength(6)]
    [MaxLength(20)]
    public string? Password { get; set; }

}
