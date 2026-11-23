
using InkSpace.Api.DTOs;
using InkSpace.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace InkSpace.Api.Controllers;


[ApiController]
[Route("api/[controller]")]

public class UserController : ControllerBase
{


    private readonly IUserService _userService;


    public UserController(IUserService userService)
    {
        _userService = userService;
    }


    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {

        var users = await _userService.GetAllAsync();

        return Ok(users);

    }



    // authentification is required
    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(Guid id)
    {
        var user = await _userService.GetByIdAsync(id);

        if (user == null)
        {
            return NotFound();
        }


        return Ok(user);

    }


    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateUserDto dto)
    {
        var user = await _userService.CreateAsync(dto);

        var response = new ApiResponse<UserResponseDto>
        {
            Data = user,
            Message = "User created successfully",
            StatusCode = 201,
        };


        return StatusCode(response.StatusCode, response);


    }
    //authentification is required
    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateAsync(Guid id, UpdateUserDto dto)
    {
        var user = await _userService.UpdateAsync(id, dto);

        var response = new ApiResponse<UserResponseDto>
        {
            Data = user,
            Message = "User Upadated successfully",
            StatusCode = 200
        };

        return StatusCode(response.StatusCode, response);
    }



    // authentification is required
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(Guid id)
    {
        var deletedUser = await _userService.DeleteAsync(id);

        if (!deletedUser)
        {
            return NotFound();
        }

        var response = new ApiResponse<object?>
        {
            Message = "User deleted successfully",
            StatusCode = 200
        };

        return StatusCode(response.StatusCode, response);
    }

}
