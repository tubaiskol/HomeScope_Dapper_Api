using HomeScope_Dapper_UI.Models.Contact;
using HomeScope_Dapper_UI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HomeScope_Dapper_UI.Controllers
{
    [AllowAnonymous]
    [AutoValidateAntiforgeryToken]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class ContactController(AdminApiClient apiClient) : Controller
    {
        [HttpGet("/Contact")]
        public IActionResult Index(string? subject = null)
        {
            var model = new ContactFormViewModel
            {
                Subject = string.IsNullOrWhiteSpace(subject)
                    ? string.Empty
                    : subject.Trim().Length > 150
                        ? subject.Trim()[..150]
                        : subject.Trim()
            };
            return View(model);
        }

        [HttpPost("/Contact")]
        public async Task<IActionResult> Index(ContactFormViewModel model, CancellationToken cancellationToken)
        {
            // Honeypot triggered: acknowledge silently without calling the API.
            if (!string.IsNullOrWhiteSpace(model.Website))
            {
                TempData["ContactSuccess"] = "Your message has been sent. Our team will review it shortly.";
                return RedirectAfterSubmit(model.ReturnPropertyId);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var payload = new
            {
                Name = model.Name.Trim(),
                Email = model.Email.Trim(),
                Subject = model.Subject.Trim(),
                Message = model.Message.Trim(),
                SendDate = DateTime.UtcNow
            };

            var response = await apiClient.SendAsync(HttpMethod.Post, "Contact", cancellationToken, payload);
            if (response.IsSuccess)
            {
                TempData["ContactSuccess"] = "Your message has been sent. Our team will get back to you soon.";
                return RedirectAfterSubmit(model.ReturnPropertyId);
            }

            if (response.ValidationErrors is { Count: > 0 })
            {
                foreach (var entry in response.ValidationErrors)
                {
                    foreach (var message in entry.Value)
                    {
                        ModelState.AddModelError(entry.Key, message);
                    }
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Your message could not be sent. Try again.");
            }

            return View(model);
        }

        private IActionResult RedirectAfterSubmit(int? returnPropertyId)
            => returnPropertyId is > 0
                ? RedirectToAction("Details", "Property", new { area = "", id = returnPropertyId.Value }, "inquiry")
                : RedirectToAction(nameof(Index));
    }
}
