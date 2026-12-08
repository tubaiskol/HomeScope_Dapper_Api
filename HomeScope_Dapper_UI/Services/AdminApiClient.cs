using System.Net.Http.Json;
using System.Text.Json;

namespace HomeScope_Dapper_UI.Services
{
    public class AdminApiClient(HttpClient client, ILogger<AdminApiClient> logger)
    {
        public async Task<T?> GetAsync<T>(string endpoint, CancellationToken cancellationToken) where T : class
        {
            try
            {
                return await client.GetFromJsonAsync<T>(endpoint, cancellationToken);
            }
            catch (Exception exception) when (exception is HttpRequestException or JsonException ||
                (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
            {
                logger.LogWarning(exception, "Could not load admin data from {Endpoint}.", endpoint);
                return null;
            }
        }

        public async Task<bool> SendAsync(HttpMethod method, string endpoint, CancellationToken cancellationToken, object? data = null)
        {
            using var request = new HttpRequestMessage(method, endpoint);
            if (data is not null)
            {
                request.Content = JsonContent.Create(data);
            }

            try
            {
                using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception exception) when (exception is HttpRequestException ||
                (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
            {
                logger.LogWarning(exception, "Could not send {Method} to {Endpoint}.", method, endpoint);
                return false;
            }
        }
    }
}
