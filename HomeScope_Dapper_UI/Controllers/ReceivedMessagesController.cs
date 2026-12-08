using HomeScope_Dapper_UI.DTOs.ContactDTOs;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Controllers
{
    public class ReceivedMessagesController(AdminApiClient apiClient) : Controller
    {
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var messages = await apiClient.GetAsync<List<ResultContactDto>>("Contact", cancellationToken);
            return View(messages?.OrderByDescending(message => message.SendDate)
                .ThenByDescending(message => message.ContactID)
                .ToList());
        }
    }
}
