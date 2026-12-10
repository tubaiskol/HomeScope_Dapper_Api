using System.Net;
using HomeScope_Dapper_UI.DTOs.EmployeeDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HomeScope_Dapper_UI.Controllers
{
    [AutoValidateAntiforgeryToken]
    [Authorize(Roles = "Admin")]
    public class EmployeeController(AdminApiClient apiClient) : Controller
    {
        private const string Endpoint = "Employees";

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var result = await apiClient.GetResultAsync<List<ResultEmployeeDto>>(Endpoint, cancellationToken);
            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpGet]
        public async Task<IActionResult> CreateEmployee(CancellationToken cancellationToken)
        {
            await LoadAgentAccounts(cancellationToken);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeDto model, CancellationToken cancellationToken)
        {
            await LoadAgentAccounts(cancellationToken);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await apiClient.SendAsync(HttpMethod.Post, Endpoint, cancellationToken, model);
            if (result.IsSuccess)
            {
                return RedirectToAction(nameof(Index));
            }

            result.AddErrorsTo(ModelState);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEmployee(int employeeId, CancellationToken cancellationToken)
        {
            var result = await apiClient.SendAsync(HttpMethod.Delete, $"{Endpoint}/{employeeId}", cancellationToken);
            if (!result.IsSuccess)
            {
                TempData["AdminDeleteError"] = result.Feedback;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateEmployee(int employeeId, CancellationToken cancellationToken)
        {
            await LoadAgentAccounts(cancellationToken);
            var result = await apiClient.GetResultAsync<UpdateEmployeeDto>($"{Endpoint}/{employeeId}", cancellationToken);
            if (result.StatusCode == HttpStatusCode.NotFound)
            {
                return NotFound();
            }

            return result.Value is null ? View("AdminRequestError", result.ErrorMessage) : View(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployee(UpdateEmployeeDto model, CancellationToken cancellationToken)
        {
            await LoadAgentAccounts(cancellationToken);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await apiClient.SendAsync(HttpMethod.Put, $"{Endpoint}/{model.EmployeeId}", cancellationToken, model);
            if (result.IsSuccess)
            {
                return RedirectToAction(nameof(Index));
            }

            result.AddErrorsTo(ModelState);
            return View(model);
        }

        private async Task LoadAgentAccounts(CancellationToken cancellationToken)
        {
            var accounts = await apiClient.GetAsync<List<AgentAccountDto>>("Employees/agent-accounts", cancellationToken);
            ViewBag.AgentAccounts = new SelectList(accounts ?? [], "UserId", "UserName");
        }
    }
}
