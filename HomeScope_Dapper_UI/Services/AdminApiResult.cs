using System.Net;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HomeScope_Dapper_UI.Services
{
    public record AdminApiResult(
        HttpStatusCode? StatusCode,
        string? ErrorMessage = null,
        IReadOnlyDictionary<string, string[]>? ValidationErrors = null)
    {
        public bool IsSuccess => (int?)StatusCode is >= 200 and < 300 && ErrorMessage is null;

        public string? Feedback => ValidationErrors is { Count: > 0 }
            ? string.Join(" ", ValidationErrors.Values.SelectMany(errors => errors))
            : ErrorMessage;

        public void AddErrorsTo(ModelStateDictionary modelState)
        {
            if (ValidationErrors is not { Count: > 0 })
            {
                modelState.AddModelError(string.Empty, ErrorMessage ?? "The request could not be completed.");
                return;
            }

            foreach (var (field, errors) in ValidationErrors)
            {
                foreach (var error in errors)
                {
                    modelState.AddModelError(field, error);
                }
            }
        }
    }

    public sealed record AdminApiResult<T>(HttpStatusCode? StatusCode, T? Value, string? ErrorMessage = null)
        : AdminApiResult(StatusCode, ErrorMessage) where T : class;
}
