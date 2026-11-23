using System.ComponentModel.DataAnnotations;

namespace InkSpace.Api.DTOs;

public class CreateUserDto
{

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [Required]
    [EmailAddress]

    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    [MaxLength(20)]
    public string Password { get; set; } = string.Empty;


}
