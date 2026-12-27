using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Services
{
    public class AdminApiClient(HttpClient client, ILogger<AdminApiClient> logger)
    {
        public async Task<T?> GetAsync<T>(string endpoint, CancellationToken cancellationToken) where T : class
            => (await GetResultAsync<T>(endpoint, cancellationToken)).Value;

        public async Task<AdminApiResult<T>> GetResultAsync<T>(string endpoint, CancellationToken cancellationToken) where T : class
        {
            try
            {
                using var response = await client.GetAsync(endpoint, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    return new(response.StatusCode, null, GetErrorMessage(response.StatusCode));
                }

                var value = response.StatusCode == HttpStatusCode.NoContent
                    ? null
                    : await response.Content.ReadFromJsonAsync<T>(cancellationToken);
                return value is null
                    ? new(response.StatusCode, null, "The API returned no data.")
                    : new(response.StatusCode, value);
            }
            catch (Exception exception) when (exception is HttpRequestException or JsonException or NotSupportedException ||
                (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
            {
                logger.LogWarning(exception, "Could not load admin data from {Endpoint}.", endpoint);
                return new(null, null, exception is JsonException or NotSupportedException
                    ? "The API returned an unreadable response."
                    : "Could not reach the API. Try again.");
            }
        }

        public async Task<AdminApiResult<T>> PostResultAsync<T>(string endpoint, object data, CancellationToken cancellationToken) where T : class
        {
            try
            {
                using var response = await client.PostAsJsonAsync(endpoint, data, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    return new(response.StatusCode, null, GetErrorMessage(response.StatusCode));
                }

                var value = await response.Content.ReadFromJsonAsync<T>(cancellationToken);
                return value is null
                    ? new(response.StatusCode, null, "The API returned no data.")
                    : new(response.StatusCode, value);
            }
            catch (Exception exception) when (exception is HttpRequestException or JsonException or NotSupportedException ||
                (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
            {
                logger.LogWarning(exception, "Could not read the API response from {Endpoint}.", endpoint);
                return new(null, null, "Could not reach the API. Try again.");
            }
        }

        public async Task<AdminApiResult> SendAsync(HttpMethod method, string endpoint, CancellationToken cancellationToken, object? data = null)
        {
            using var request = new HttpRequestMessage(method, endpoint);
            if (data is not null)
            {
                request.Content = JsonContent.Create(data);
            }

            try
            {
                using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    return new(response.StatusCode);
                }

                var errors = await ReadValidationErrorsAsync(response, cancellationToken);
                return new(response.StatusCode, GetErrorMessage(response.StatusCode), errors);
            }
            catch (Exception exception) when (exception is HttpRequestException ||
                (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
            {
                logger.LogWarning(exception, "Could not send {Method} to {Endpoint}.", method, endpoint);
                return new(null, "Could not reach the API. Try again.");
            }
        }

        private static async Task<IReadOnlyDictionary<string, string[]>?> ReadValidationErrorsAsync(
            HttpResponseMessage response, CancellationToken cancellationToken)
        {
            if (response.StatusCode is not (HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity) ||
                response.Content.Headers.ContentType?.MediaType?.EndsWith("json", StringComparison.OrdinalIgnoreCase) != true)
            {
                return null;
            }

            try
            {
                var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(cancellationToken);
                return problem?.Errors is { Count: > 0 } errors
                    ? new Dictionary<string, string[]>(errors)
                    : null;
            }
            catch (Exception exception) when (exception is JsonException or NotSupportedException)
            {
                return null;
            }
        }

        private static string GetErrorMessage(HttpStatusCode statusCode) => statusCode switch
        {
            HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity => "The submitted data is invalid. Check the fields and try again.",
            HttpStatusCode.Unauthorized => "The API requires authentication.",
            HttpStatusCode.Forbidden => "You do not have permission to perform this action.",
            HttpStatusCode.NotFound => "The requested record was not found.",
            HttpStatusCode.Conflict => "The request conflicts with existing data.",
            HttpStatusCode.TooManyRequests => "Too many requests. Please wait a moment and try again.",
            _ => $"The API returned HTTP {(int)statusCode}. Try again."
        };
    }
}
