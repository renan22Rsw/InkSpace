using InkSpace.Api.Data;
using InkSpace.Api.DTOs;
using InkSpace.Api.Exceptions;
using InkSpace.Api.Models;
using InkSpace.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InkSpace.Api.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _dbContext;

    private readonly IPasswordHasher<User> _passwordHasher;

    private readonly ILogger<UserService> _logger;



    public UserService(AppDbContext dbContext, IPasswordHasher<User> passwordHasher, ILogger<UserService> logger)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }


    public async Task<List<UserResponseDto>> GetAllAsync()
    {

        return await _dbContext.Users.Select(u => new UserResponseDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            CreatedAt = u.CreatedAt,
            UpdatedAt = u.UpdatedAt
        })
            .ToListAsync();
    }


    public async Task<UserResponseDto> GetByIdAsync(Guid id)
    {
        var user = await _dbContext.Users.Where(u => u.Id == id).Select(u => new UserResponseDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            CreatedAt = u.CreatedAt,
            UpdatedAt = u.UpdatedAt
        }).FirstOrDefaultAsync();


        if (user == null)
        {
            throw new NotFoundException("User not found");
        }


        return user;
    }


    public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
    {

        var existingUser = await _dbContext.Users.AnyAsync(u => u.Email == dto.Email);

        if (existingUser)
        {

            throw new AlreadyExistsException("User Already Exists.");


        }


        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Email = dto.Email,
            HashPassword = String.Empty

        };

        user.HashPassword = _passwordHasher.HashPassword(user, dto.Password);


        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("User {UserId} created successfully", user.Id);

        return new UserResponseDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };

    }



    public async Task<UserResponseDto> UpdateAsync(Guid id, UpdateUserDto dto)
    {

        var existingUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);

        if (existingUser == null)
        {
            throw new NotFoundException("User Not Found.");
        }


        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            var emailExists = await _dbContext.Users.AnyAsync(u => u.Email == dto.Email && u.Id != id);

            if (emailExists)
            {
                throw new AlreadyExistsException("Email already in use.");
            }


            existingUser.Email = dto.Email;

        }


        if (!string.IsNullOrWhiteSpace(dto.Password))
        {
            existingUser.HashPassword = _passwordHasher.HashPassword(existingUser, dto.Password);
        }

        if (!string.IsNullOrWhiteSpace(dto.Name))
        {
            existingUser.Name = dto.Name;
        }




        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("User {UserId} updated successfully", existingUser.Id);

        return new UserResponseDto
        {
            Id = existingUser.Id,
            Name = existingUser.Name,
            Email = existingUser.Email,
            CreatedAt = existingUser.CreatedAt,
            UpdatedAt = existingUser.UpdatedAt
        };


    }



    public async Task<bool> DeleteAsync(Guid id)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);

        if (user == null)
        {
            throw new NotFoundException("user not found");
        }

        _dbContext.Users.Remove(user);



        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("User deleted successfully");

        return true;


    }

}
