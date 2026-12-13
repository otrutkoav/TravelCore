using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using TourCore.Identity.Application;
using TourCore.Identity.Contracts;
using TourCore.Shared.Pagination;

namespace TourCore.Identity.Api.Controllers;

[ApiController]
[Authorize(Policy = ManagementAuthorization.Policy)]
[Route("api/v1")]
public sealed class AccountsController(AccountAdministration administration) : ControllerBase
{
    /// <summary>Список доступных для назначения ролей.</summary>
    [HttpGet("roles")]
    public Task<string[]> Roles(CancellationToken cancellationToken)
    {
        return administration.RolesAsync(cancellationToken);
    }

    /// <summary>Поиск пользователей по имени, почте, роли и статусу.</summary>
    [HttpGet("users")]
    public Task<PagedResponse<AccountDto>> List([FromQuery] AccountQuery query, CancellationToken cancellationToken)
    {
        return administration.ListAsync(query, cancellationToken);
    }

    /// <summary>Карточка пользователя с текущей версией.</summary>
    [HttpGet("users/{id}")]
    public Task<AccountDto> Get(string id, CancellationToken cancellationToken)
    {
        return administration.GetAsync(id, cancellationToken);
    }

    /// <summary>Создание пользователя и назначение ролей.</summary>
    [HttpPost("users")]
    public async Task<ActionResult<AccountDto>> Create(CreateAccount request, CancellationToken cancellationToken)
    {
        var account = await administration.CreateAsync(User.GetClaim(OpenIddictConstants.Claims.Subject)!, request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = account.Id }, account);
    }

    /// <summary>Замена прав, изменение статуса и снятие временной блокировки.</summary>
    [HttpPut("users/{id}/access")]
    public Task<AccountDto> Update(string id, UpdateAccess request, CancellationToken cancellationToken)
    {
        return administration.UpdateAsync(User.GetClaim(OpenIddictConstants.Claims.Subject)!, id, request, cancellationToken);
    }
}
