using Microsoft.AspNetCore.Http;
using HomeScope_Dapper_Api.DTOs.ContactDTOs;
using HomeScope_Dapper_Api.Hubs;
using HomeScope_Dapper_Api.Repositories.ContactRepository;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace HomeScope_Dapper_Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    [ApiController]
    public class ContactController(IContactRepository contactRepository, LiveNotifications notifications) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<ResultContactDto>>> GetAllContacts()
        {
            return Ok(await contactRepository.GetAllContactsAsync());
        }

        [HttpGet("last-4-contacts")]
        public async Task<ActionResult<List<ResultContactDto>>> GetLatestContacts()
        {
            return Ok(await contactRepository.GetLatestContactsAsync());
        }

        [HttpGet("{contactId:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GetContactDto>> GetContactById(int contactId)
        {
            var contact = await contactRepository.GetContactByIdAsync(contactId);
            return contact is null ? NotFound() : Ok(contact);
        }

        [AllowAnonymous]
        [HttpPost]
        [EnableRateLimiting("contact")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateContact(CreateContactDto contactDto)
        {
            contactDto.Name = contactDto.Name.Trim();
            contactDto.Subject = contactDto.Subject.Trim();
            contactDto.Email = contactDto.Email.Trim();
            contactDto.Message = contactDto.Message.Trim();
            contactDto.SendDate = DateTime.UtcNow;

            var contactId = await contactRepository.CreateContactAsync(contactDto);
            await notifications.MessagesChangedAsync();
            return CreatedAtAction(nameof(GetContactById), new { contactId }, new { contactId });
        }

        [HttpDelete("{contactId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteContact(int contactId)
        {
            var deleted = await contactRepository.DeleteContactAsync(contactId);
            if (!deleted)
            {
                return NotFound();
            }

            await notifications.MessagesChangedAsync();
            return NoContent();
        }
    }
}
