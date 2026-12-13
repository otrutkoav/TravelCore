using System.ComponentModel.DataAnnotations;

namespace TourCore.Identity.Contracts;

/// <summary>Подтверждение текущего пароля.</summary>
public class ConfirmPassword
{
    [Required, MaxLength(256)]
    public required string CurrentPassword { get; init; }
}

/// <summary>Смена пароля текущего пользователя.</summary>
public sealed class ChangePassword : ConfirmPassword
{
    [Required, MaxLength(256)]
    public required string NewPassword { get; init; }
}

/// <summary>Код для передачи проверенному владельцу учётной записи.</summary>
public sealed class RecoveryCode
{
    public required string Code { get; init; }
    public required int ExpiresInSeconds { get; init; }
}

/// <summary>Восстановление пароля по имени и коду.</summary>
public sealed class ResetPassword
{
    [Required, MaxLength(256)]
    public required string Username { get; init; }

    [Required, MaxLength(2048)]
    public required string Code { get; init; }

    [Required, MaxLength(256)]
    public required string NewPassword { get; init; }
}
