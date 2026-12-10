using HomeScope_Dapper_UI.DTOs.ToDoListDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace HomeScope_Dapper_UI.Controllers
{
    [AutoValidateAntiforgeryToken]
    [Authorize(Roles = "Admin")]
    public class ToDoListController(AdminApiClient apiClient) : Controller
    {
        private const string Endpoint = "ToDoList";
        public const int DescriptionMaxLength = 200;

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
            => View(await LoadTasksAsync(cancellationToken));

        [HttpGet]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public async Task<IActionResult> Board(CancellationToken cancellationToken)
        {
            var tasks = await LoadTasksAsync(cancellationToken);
            return tasks is not null ? PartialView("_TaskBoard", tasks) : StatusCode(StatusCodes.Status502BadGateway);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string? description, CancellationToken cancellationToken)
        {
            description = description?.Trim();
            if (string.IsNullOrEmpty(description) || description.Length > DescriptionMaxLength)
            {
                return InvalidDescription();
            }

            var saved = await apiClient.SendAsync(HttpMethod.Post, Endpoint, cancellationToken, new { description, status = false });
            return RedirectWithFeedback(saved, "Task added.");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, string? description, CancellationToken cancellationToken)
        {
            description = description?.Trim();
            if (string.IsNullOrEmpty(description) || description.Length > DescriptionMaxLength)
            {
                return InvalidDescription();
            }

            var saved = await apiClient.SendAsync(HttpMethod.Patch, $"{Endpoint}/{id}", cancellationToken, new { description });
            return RedirectWithFeedback(saved, "Task updated.");
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id, bool? status, CancellationToken cancellationToken)
        {
            if (status is null)
            {
                TempData["TaskError"] = "Choose a valid task status.";
                return RedirectToAction(nameof(Index));
            }

            var saved = await apiClient.SendAsync(HttpMethod.Patch, $"{Endpoint}/{id}", cancellationToken, new { status = status.Value });
            return RedirectWithFeedback(saved, "Task status updated.");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await apiClient.SendAsync(HttpMethod.Delete, $"{Endpoint}/{id}", cancellationToken);
            return RedirectWithFeedback(deleted, "Task deleted.");
        }

        private async Task<List<ResultToDoListDto>?> LoadTasksAsync(CancellationToken cancellationToken)
        {
            var tasks = await apiClient.GetAsync<List<ResultToDoListDto>>(Endpoint, cancellationToken);
            return tasks?.OrderByDescending(task => task.ToDoListID).ToList();
        }

        private IActionResult InvalidDescription()
        {
            TempData["TaskError"] = $"Enter a task description of up to {DescriptionMaxLength} characters.";
            return RedirectToAction(nameof(Index));
        }

        private IActionResult RedirectWithFeedback(AdminApiResult result, string successMessage)
        {
            TempData[result.IsSuccess ? "TaskSuccess" : "TaskError"] = result.IsSuccess ? successMessage : result.Feedback;
            return RedirectToAction(nameof(Index));
        }
    }
}
