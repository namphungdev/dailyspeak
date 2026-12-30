using DailySpeak.Application.DTOs.Request;
using DailySpeak.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DailySpeak.Api.Controllers;

[Authorize]
[ApiController]
public class BaseApiController : ControllerBase
{
    protected void InjectMetaIfMissing<T>(BaseRequest<T> request)
    {
        if (request.Meta == null)
            request.Meta = new RequestMeta();

        if (HttpContext.Items.TryGetValue("InjectedMeta", out object? rawMeta) && rawMeta is Dictionary<string, string> meta)
        {
            request.Meta.RequestId ??= meta.GetValueOrDefault("requestId");
            request.Meta.ClientIp ??= meta.GetValueOrDefault("clientIp");
            request.Meta.UserAgent ??= meta.GetValueOrDefault("userAgent");
            request.Meta.Locale ??= meta.GetValueOrDefault("locale");
        }
    }

    protected Guid GetCurrentUserId()
    {
        var rawUserId = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(rawUserId, out var userId) || userId == Guid.Empty)
        {
            throw new TokenInvalidException();
        }

        return userId;
    }
}
