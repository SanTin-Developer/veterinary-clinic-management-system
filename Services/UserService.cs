using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Common;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Models.Entities;

namespace VeterinaryClinicManagementSystem.Services;

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken ct = default);
    Task<UserDto> GetByIdAsync(long id, CancellationToken ct = default);
    Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<UserDto> UpdateAsync(long id, UpdateUserRequest request, CancellationToken ct = default);
    Task DeleteAsync(long id, CancellationToken ct = default);
}

public class UserService : IUserService
{
    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserService(ApplicationDbContext db, IPasswordHasher<User> passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Users
            .AsNoTracking()
            .OrderBy(u => u.UserId)
            .Select(u => new UserDto(
                u.UserId,
                u.RoleId,
                u.EmployeeId,
                u.Username,
                u.Email,
                u.IsActive,
                u.LastLoginAt,
                u.CreatedAt,
                u.UpdatedAt))
            .ToListAsync(ct);
    }

    public async Task<UserDto> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserId == id, ct)
            ?? throw new NotFoundException("User not found.");

        return Map(entity);
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var username = Guard.Required(request.Username, nameof(request.Username));
        var email = Guard.Required(request.Email, nameof(request.Email));
        var password = Guard.Required(request.Password, nameof(request.Password));

        var entity = new User
        {
            RoleId = request.RoleId,
            EmployeeId = request.EmployeeId,
            Username = username,
            Email = email,
            IsActive = request.IsActive,
            CreatedAt = DateTimeOffset.UtcNow
        };

        entity.PasswordHash = _passwordHasher.HashPassword(entity, password);

        _db.Users.Add(entity);
        await _db.SaveChangesAsync(ct);

        return Map(entity);
    }

    public async Task<UserDto> UpdateAsync(long id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var entity = await _db.Users.FirstOrDefaultAsync(u => u.UserId == id, ct)
            ?? throw new NotFoundException("User not found.");

        entity.RoleId = request.RoleId;
        entity.EmployeeId = request.EmployeeId;
        entity.Username = Guard.Required(request.Username, nameof(request.Username));
        entity.Email = Guard.Required(request.Email, nameof(request.Email));
        entity.IsActive = request.IsActive;

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            entity.PasswordHash = _passwordHasher.HashPassword(entity, request.Password);
        }

        await _db.SaveChangesAsync(ct);
        return Map(entity);
    }

    public async Task DeleteAsync(long id, CancellationToken ct = default)
    {
        var entity = await _db.Users.FirstOrDefaultAsync(u => u.UserId == id, ct)
            ?? throw new NotFoundException("User not found.");

        _db.Users.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }

    private static UserDto Map(User u)
        => new(
            u.UserId,
            u.RoleId,
            u.EmployeeId,
            u.Username,
            u.Email,
            u.IsActive,
            u.LastLoginAt,
            u.CreatedAt,
            u.UpdatedAt);
}
