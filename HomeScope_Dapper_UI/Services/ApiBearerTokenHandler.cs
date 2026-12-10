using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;

namespace HomeScope_Dapper_UI.Services;

public class ApiBearerTokenHandler(IHttpContextAccessor accessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = accessor.HttpContext is { } context
            ? await context.GetTokenAsync("access_token")
            : null;
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
