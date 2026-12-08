using HomeScope_Dapper_UI.DTOs.ToDoListDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class ToDoListController(AdminApiClient apiClient) : Controller
    {
        private const string Endpoint = "ToDoList";
        public const int DescriptionMaxLength = 200;

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var tasks = await apiClient.GetAsync<List<ResultToDoListDto>>(Endpoint, cancellationToken);
            return View(tasks?.OrderByDescending(task => task.ToDoListID).ToList());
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
            return RedirectWithFeedback(saved, "Task added.", "The task could not be added.");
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
            return RedirectWithFeedback(saved, "Task updated.", "The task could not be updated.");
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
            return RedirectWithFeedback(saved, "Task status updated.", "The task status could not be updated.");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await apiClient.SendAsync(HttpMethod.Delete, $"{Endpoint}/{id}", cancellationToken);
            return RedirectWithFeedback(deleted, "Task deleted.", "The task could not be deleted.");
        }

        private IActionResult InvalidDescription()
        {
            TempData["TaskError"] = $"Enter a task description of up to {DescriptionMaxLength} characters.";
            return RedirectToAction(nameof(Index));
        }

        private IActionResult RedirectWithFeedback(bool succeeded, string successMessage, string errorMessage)
        {
            TempData[succeeded ? "TaskSuccess" : "TaskError"] = succeeded ? successMessage : errorMessage;
            return RedirectToAction(nameof(Index));
        }
    }
}
