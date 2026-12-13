using System.ComponentModel.DataAnnotations;

namespace TourCore.Identity.Contracts;

/// <summary>Параметры поиска пользователей в порядке имени и идентификатора.</summary>
public sealed class AccountQuery
{
    [MaxLength(256)]
    public string? Search { get; init; }

    public bool? IsActive { get; init; }

    [MaxLength(256)]
    public string? Role { get; init; }

    [Range(1, 4_000_000)]
    public int PageNumber { get; init; } = 1;

    [Range(1, 500)]
    public int PageSize { get; init; } = 20;
}

/// <summary>Создание пользователя с начальным набором ролей.</summary>
public sealed class CreateAccount
{
    [Required, MaxLength(256)]
    public required string Username { get; init; }

    [Required, EmailAddress, MaxLength(256)]
    public required string Email { get; init; }

    [Required, MaxLength(256)]
    public required string Password { get; init; }

    [Required, MaxLength(32)]
    public string[] Roles { get; init; } = [];
}

/// <summary>Полная замена ролей и статуса с проверкой версии.</summary>
public sealed class UpdateAccess
{
    [Required]
    public required string Version { get; init; }

    public required bool IsActive { get; init; }

    [Required, MaxLength(32)]
    public required string[] Roles { get; init; }

    public bool Unlock { get; init; }
}

/// <summary>Учётная запись без реквизитов аутентификации.</summary>
public sealed record AccountDto(
    string Id,
    string Username,
    string Email,
    bool IsActive,
    DateTimeOffset? LockoutEnd,
    DateTime CreatedAtUtc,
    DateTime? LastLoginAtUtc,
    string[] Roles,
    string Version);
